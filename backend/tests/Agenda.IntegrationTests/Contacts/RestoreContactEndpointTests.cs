using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Agenda.Application.Authentication;
using Agenda.Application.Contacts;
using Agenda.Application.Contacts.Queries;
using Agenda.IntegrationTests.Infrastructure;
using FluentAssertions;

namespace Agenda.IntegrationTests.Contacts;

[Collection(PostgresCollection.Name)]
public sealed class RestoreContactEndpointTests(PostgresFixture postgresFixture)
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
    public async Task Delete_releases_active_values_and_restore_keeps_only_unassigned_values()
    {
        var source = await CreateContactAsync(
            _client,
            "Source Contact",
            "source@example.com",
            "11987654321");
        var deleteResponse = await _client.DeleteAsync($"/api/contacts/{source.Id}");
        var replacement = await CreateContactAsync(
            _client,
            "Replacement Contact",
            "source@example.com",
            "11987654321");
        var restoreResponse = await _client.PostAsync(
            $"/api/contacts/{source.Id}/restore",
            content: null);
        var deletedResponse = await _client.GetAsync("/api/contacts/deleted");
        var deletedPage = await deletedResponse.Content.ReadFromJsonAsync<ContactPageResponse>();
        var activeResponse = await _client.GetAsync($"/api/contacts/{source.Id}");

        deleteResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);
        replacement.Should().NotBeNull();
        restoreResponse.StatusCode.Should().Be(HttpStatusCode.Conflict);
        deletedPage!.Items.Should().ContainSingle()
            .Which.Id.Should().Be(source.Id);
        activeResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Restore_merges_same_name_even_when_no_source_values_can_transfer()
    {
        var source = await CreateContactAsync(
            _client,
            "Merge Contact",
            "merge@example.com",
            "11987654321");
        (await _client.DeleteAsync($"/api/contacts/{source.Id}"))
            .StatusCode.Should().Be(HttpStatusCode.NoContent);
        var target = await CreateContactAsync(
            _client,
            "Merge Contact",
            "merge@example.com",
            "11987654321");

        var response = await _client.PostAsync(
            $"/api/contacts/{source.Id}/restore",
            content: null);
        var restored = await response.Content.ReadFromJsonAsync<ContactResponse>();

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        restored!.Id.Should().Be(target.Id);
        restored.Emails.Should().Equal("merge@example.com");
        restored.Phones.Should().Equal("11987654321");
        (await _client.GetAsync($"/api/contacts/{source.Id}"))
            .StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Restore_filters_values_already_owned_by_another_contact()
    {
        var source = await CreateContactAsync(
            _client,
            "Filtered Contact",
            "shared@example.com",
            "11987654321");
        (await _client.DeleteAsync($"/api/contacts/{source.Id}"))
            .StatusCode.Should().Be(HttpStatusCode.NoContent);
        await CreateContactAsync(
            _client,
            "Value Owner",
            "shared@example.com",
            "21987654321");

        var response = await _client.PostAsync(
            $"/api/contacts/{source.Id}/restore",
            content: null);
        var restored = await response.Content.ReadFromJsonAsync<ContactResponse>();

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        restored!.Id.Should().Be(source.Id);
        restored.Emails.Should().BeEmpty();
        restored.Phones.Should().Equal("11987654321");
    }

    [Fact]
    public async Task Another_user_cannot_delete_or_restore_a_contact()
    {
        var source = await CreateContactAsync(
            _client,
            "Private Lifecycle Contact",
            "private-lifecycle@example.com",
            "11987654321");
        (await _client.DeleteAsync($"/api/contacts/{source.Id}"))
            .StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var otherUserClient = _factory.CreateClient();
        await AuthenticateAsync(otherUserClient);

        var deleteResponse = await otherUserClient.DeleteAsync($"/api/contacts/{source.Id}");
        var restoreResponse = await otherUserClient.PostAsync(
            $"/api/contacts/{source.Id}/restore",
            content: null);

        deleteResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
        restoreResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
        (await _client.GetAsync("/api/contacts/deleted"))
            .StatusCode.Should().Be(HttpStatusCode.OK);
    }

    private static async Task AuthenticateAsync(HttpClient client)
    {
        var response = await client.PostAsJsonAsync(
            "/api/auth/register",
            new
            {
                email = $"lifecycle-{Guid.NewGuid():N}@example.com",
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
