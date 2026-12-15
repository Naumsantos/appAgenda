using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Agenda.Infrastructure.Persistence;
using Agenda.IntegrationTests.Infrastructure;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Agenda.IntegrationTests.Authentication;

[Collection(PostgresCollection.Name)]
public sealed class AuthenticationEndpointTests(PostgresFixture postgresFixture)
    : IAsyncLifetime
{
    private AgendaApiFactory _factory = null!;
    private HttpClient _client = null!;

    public Task InitializeAsync()
    {
        _factory = new AgendaApiFactory(postgresFixture);
        _client = _factory.CreateClient();
        return Task.CompletedTask;
    }

    public async Task DisposeAsync()
    {
        _client.Dispose();
        await _factory.DisposeAsync();
    }

    [Fact]
    public async Task Register_returns_access_token_with_immutable_user_id_subject()
    {
        var email = NewEmail();
        var response = await _client.PostAsJsonAsync(
            "/api/auth/register",
            new { email, password = "Strong!Password123" });

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var token = await response.Content.ReadFromJsonAsync<TokenResponse>();
        token.Should().NotBeNull();
        token!.TokenType.Should().Be("Bearer");
        token.ExpiresAtUtc.Should().BeAfter(DateTimeOffset.UtcNow);
        Guid.TryParse(token.UserId, out var userId).Should().BeTrue();

        var claims = new JwtSecurityTokenHandler().ReadJwtToken(token.AccessToken);
        claims.Subject.Should().Be(userId.ToString());
    }

    [Fact]
    public async Task Register_rejects_duplicate_email_without_revealing_identity_details()
    {
        var email = NewEmail();
        var initial = await _client.PostAsJsonAsync(
            "/api/auth/register",
            new { email, password = "Strong!Password123" });
        initial.StatusCode.Should().Be(HttpStatusCode.Created);

        var duplicate = await _client.PostAsJsonAsync(
            "/api/auth/register",
            new { email = email.ToUpperInvariant(), password = "Strong!Password123" });

        duplicate.StatusCode.Should().Be(HttpStatusCode.Conflict);
        var body = await duplicate.Content.ReadAsStringAsync();
        body.ToLowerInvariant().Should().Contain("email");
        body.Should().NotContain("NormalizedEmail");
        body.Should().NotContain("PasswordHash");

        using var scope = _factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AgendaDbContext>();
        (await dbContext.Users.CountAsync(user =>
                user.NormalizedEmail == email.ToUpperInvariant()))
            .Should().Be(1);
    }

    [Fact]
    public async Task Login_returns_token_for_valid_credentials_and_generic_401_for_invalid_credentials()
    {
        var email = NewEmail();
        const string password = "Strong!Password123";
        var registration = await _client.PostAsJsonAsync(
            "/api/auth/register",
            new { email, password });
        var registeredToken = await registration.Content.ReadFromJsonAsync<TokenResponse>();

        var login = await _client.PostAsJsonAsync(
            "/api/auth/login",
            new { email = email.ToUpperInvariant(), password });

        login.StatusCode.Should().Be(HttpStatusCode.OK);
        var token = await login.Content.ReadFromJsonAsync<TokenResponse>();
        token!.UserId.Should().Be(registeredToken!.UserId);

        var wrongPassword = await _client.PostAsJsonAsync(
            "/api/auth/login",
            new { email, password = "Wrong!Password123" });
        var unknownEmail = await _client.PostAsJsonAsync(
            "/api/auth/login",
            new { email = NewEmail(), password });

        wrongPassword.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        unknownEmail.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        using var wrongPasswordProblem = JsonDocument.Parse(
            await wrongPassword.Content.ReadAsStringAsync());
        using var unknownEmailProblem = JsonDocument.Parse(
            await unknownEmail.Content.ReadAsStringAsync());
        wrongPasswordProblem.RootElement.GetProperty("detail").GetString()
            .Should().Be(unknownEmailProblem.RootElement.GetProperty("detail").GetString());
    }

    [Fact]
    public async Task Protected_contact_endpoint_rejects_missing_bearer_token()
    {
        var response = await _client.GetAsync("/api/contacts");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    private static string NewEmail() => $"person-{Guid.NewGuid():N}@example.com";

    private sealed record TokenResponse(
        string AccessToken,
        string TokenType,
        DateTimeOffset ExpiresAtUtc,
        string UserId);
}
