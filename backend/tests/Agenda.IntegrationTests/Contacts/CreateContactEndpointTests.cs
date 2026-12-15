using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Agenda.Application.Authentication;
using Agenda.Application.Contacts;
using Agenda.Infrastructure.Persistence;
using Agenda.IntegrationTests.Infrastructure;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Agenda.IntegrationTests.Contacts;

[Collection(PostgresCollection.Name)]
public sealed class CreateContactEndpointTests(PostgresFixture postgresFixture)
    : IAsyncLifetime
{
    private AgendaApiFactory _factory = null!;
    private HttpClient _client = null!;
    private Guid _userId;

    public async Task InitializeAsync()
    {
        _factory = new AgendaApiFactory(postgresFixture);
        _client = _factory.CreateClient();

        var registration = await _client.PostAsJsonAsync(
            "/api/auth/register",
            new
            {
                email = $"contact-owner-{Guid.NewGuid():N}@example.com",
                password = "Strong!Password123"
            });
        registration.StatusCode.Should().Be(HttpStatusCode.Created);
        var token = await registration.Content.ReadFromJsonAsync<AuthenticationResponse>();
        token.Should().NotBeNull();
        _userId = token!.UserId;
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token.AccessToken);
    }

    public async Task DisposeAsync()
    {
        _client.Dispose();
        await _factory.DisposeAsync();
    }

    [Fact]
    public async Task Create_normalizes_values_and_returns_creation_timestamps()
    {
        var response = await _client.PostAsJsonAsync(
            "/api/contacts",
            new
            {
                name = "  Example Contact  ",
                emails = new[] { " Person@Example.com " },
                phones = new[] { "(11) 98765-4321" }
            });

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var contact = await response.Content.ReadFromJsonAsync<ContactResponse>();
        contact.Should().NotBeNull();
        contact!.Name.Should().Be("Example Contact");
        contact.Emails.Should().ContainSingle().Which.Should().Be("person@example.com");
        contact.Phones.Should().ContainSingle().Which.Should().Be("11987654321");
        contact.CreatedAtUtc.Should().Be(contact.UpdatedAtUtc);
    }

    [Fact]
    public async Task Create_duplicate_email_returns_field_error_without_partial_write()
    {
        await CreateAsync("Original Contact", "shared@example.com", "11987654321");

        var response = await _client.PostAsJsonAsync(
            "/api/contacts",
            new
            {
                name = "Second Contact",
                emails = new[] { "SHARED@example.com" },
                phones = new[] { "21987654321" }
            });

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
        using var problem = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        problem.RootElement.GetProperty("errors").GetProperty("emails")
            .EnumerateArray().Should().ContainSingle()
            .Which.GetString().Should().Contain("email");
        (await GetOwnedContactCountAsync()).Should().Be(1);
    }

    [Fact]
    public async Task Create_duplicate_phone_returns_field_error_without_partial_write()
    {
        await CreateAsync("Original Contact", "original@example.com", "11987654321");

        var response = await _client.PostAsJsonAsync(
            "/api/contacts",
            new
            {
                name = "Second Contact",
                emails = new[] { "second@example.com" },
                phones = new[] { "(11) 98765-4321" }
            });

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
        using var problem = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        problem.RootElement.GetProperty("errors").GetProperty("phones")
            .EnumerateArray().Should().ContainSingle()
            .Which.GetString().Should().Contain("phone");
        (await GetOwnedContactCountAsync()).Should().Be(1);
    }

    [Fact]
    public async Task Create_duplicate_name_is_case_insensitive_but_accent_sensitive()
    {
        await CreateAsync("João Silva", "original@example.com", "11987654321");

        var sameName = await _client.PostAsJsonAsync(
            "/api/contacts",
            new
            {
                name = "JOÃO SILVA",
                emails = new[] { "second@example.com" },
                phones = new[] { "21987654321" }
            });
        var accentedDifferentName = await _client.PostAsJsonAsync(
            "/api/contacts",
            new
            {
                name = "Joao Silva",
                emails = new[] { "third@example.com" },
                phones = new[] { "31987654321" }
            });

        sameName.StatusCode.Should().Be(HttpStatusCode.Conflict);
        accentedDifferentName.StatusCode.Should().Be(HttpStatusCode.Created);
        (await GetOwnedContactCountAsync()).Should().Be(2);
    }

    private async Task CreateAsync(string name, string email, string phone)
    {
        var response = await _client.PostAsJsonAsync(
            "/api/contacts",
            new { name, emails = new[] { email }, phones = new[] { phone } });
        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    private async Task<int> GetOwnedContactCountAsync()
    {
        using var scope = _factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AgendaDbContext>();
        return await dbContext.Contacts.CountAsync(contact => contact.UserId == _userId);
    }
}
