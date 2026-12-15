using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Agenda.Application.Authentication;
using Agenda.Application.Contacts;
using Agenda.IntegrationTests.Infrastructure;
using FluentAssertions;

namespace Agenda.IntegrationTests.Contacts;

[Collection(PostgresCollection.Name)]
public sealed class UpdateContactEndpointTests(PostgresFixture postgresFixture)
    : IAsyncLifetime
{
    private AgendaApiFactory _factory = null!;
    private HttpClient _client = null!;

    public async Task InitializeAsync()
    {
        _factory = new AgendaApiFactory(postgresFixture);
        _client = _factory.CreateClient();
        await AuthenticateAsync(_client);
    }

    public async Task DisposeAsync()
    {
        _client.Dispose();
        await _factory.DisposeAsync();
    }

    [Fact]
    public async Task Update_accepts_existing_values_and_rejects_another_contacts_values_atomically()
    {
        var contact = await CreateContactAsync(
            _client,
            "Original Contact",
            "original@example.com",
            "11987654321");
        var otherContact = await CreateContactAsync(
            _client,
            "Other Contact",
            "other@example.com",
            "21987654321");

        var ownValuesResponse = await _client.PutAsJsonAsync(
            $"/api/contacts/{contact.Id}",
            new
            {
                name = "Updated Contact",
                emails = new[] { "ORIGINAL@example.com" },
                phones = new[] { "(11) 98765-4321" }
            });
        var conflictingResponse = await _client.PutAsJsonAsync(
            $"/api/contacts/{contact.Id}",
            new
            {
                name = "Should Roll Back",
                emails = otherContact.Emails,
                phones = new[] { "31987654321" }
            });
        var currentResponse = await _client.GetAsync($"/api/contacts/{contact.Id}");
        var currentContact = await currentResponse.Content.ReadFromJsonAsync<ContactResponse>();

        ownValuesResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        conflictingResponse.StatusCode.Should().Be(HttpStatusCode.Conflict);
        currentContact!.Name.Should().Be("Updated Contact");
        currentContact.Emails.Should().Equal("original@example.com");
        currentContact.Phones.Should().Equal("11987654321");
    }

    [Fact]
    public async Task Update_returns_not_found_for_another_users_contact()
    {
        var contact = await CreateContactAsync(
            _client,
            "Private Contact",
            "private@example.com",
            "11987654321");
        using var otherUserClient = _factory.CreateClient();
        await AuthenticateAsync(otherUserClient);

        var response = await otherUserClient.PutAsJsonAsync(
            $"/api/contacts/{contact.Id}",
            new
            {
                name = "Attempted Update",
                emails = new[] { "attempt@example.com" },
                phones = new[] { "21987654321" }
            });

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    private static async Task AuthenticateAsync(HttpClient client)
    {
        var response = await client.PostAsJsonAsync(
            "/api/auth/register",
            new
            {
                email = $"editor-{Guid.NewGuid():N}@example.com",
                password = "Strong!Password123"
            });
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var token = await response.Content.ReadFromJsonAsync<AuthenticationResponse>();
        token.Should().NotBeNull();
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token!.AccessToken);
    }

    private static async Task<ContactResponse> CreateContactAsync(
        HttpClient client,
        string name,
        string email,
        string phone)
    {
        var response = await client.PostAsJsonAsync(
            "/api/contacts",
            new { name, emails = new[] { email }, phones = new[] { phone } });
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        return (await response.Content.ReadFromJsonAsync<ContactResponse>())!;
    }
}
