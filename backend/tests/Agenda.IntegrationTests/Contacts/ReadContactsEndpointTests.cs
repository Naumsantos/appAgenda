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
public sealed class ReadContactsEndpointTests(PostgresFixture postgresFixture)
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
    public async Task Get_contacts_returns_ten_items_per_page_in_deterministic_name_order()
    {
        for (var index = 0; index < 11; index++)
        {
            await CreateContactAsync(
                _client,
                $"Contact {index:D2}",
                $"person-{index}@example.com",
                $"11{index:D9}");
        }

        var firstPageResponse = await _client.GetAsync("/api/contacts");
        var secondPageResponse = await _client.GetAsync("/api/contacts?page=2&pageSize=10");
        var firstPage = await firstPageResponse.Content.ReadFromJsonAsync<ContactPageResponse>();
        var secondPage = await secondPageResponse.Content.ReadFromJsonAsync<ContactPageResponse>();

        firstPageResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        secondPageResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        firstPage!.Items.Should().HaveCount(10);
        firstPage.Page.Should().Be(1);
        firstPage.PageSize.Should().Be(10);
        firstPage.TotalCount.Should().Be(11);
        firstPage.TotalPages.Should().Be(2);
        firstPage.Items.First().Name.Should().Be("Contact 00");
        firstPage.Items.Last().Name.Should().Be("Contact 09");
        secondPage!.Items.Should().ContainSingle()
            .Which.Name.Should().Be("Contact 10");
    }

    [Fact]
    public async Task Get_contacts_searches_name_and_email_substrings_and_resets_to_first_page()
    {
        await CreateContactAsync(
            _client,
            "Ana Example",
            "support-team@example.com",
            "11987654321");
        await CreateContactAsync(
            _client,
            "Bruno Example",
            "bruno@example.com",
            "21987654321");

        var nameResponse = await _client.GetAsync("/api/contacts?page=1&search=ana");
        var emailResponse = await _client.GetAsync("/api/contacts?search=support-team");
        var namePage = await nameResponse.Content.ReadFromJsonAsync<ContactPageResponse>();
        var emailPage = await emailResponse.Content.ReadFromJsonAsync<ContactPageResponse>();

        namePage!.Page.Should().Be(1);
        namePage.Items.Should().ContainSingle().Which.Name.Should().Be("Ana Example");
        emailPage!.Items.Should().ContainSingle()
            .Which.Emails.Should().Contain("support-team@example.com");
    }

    [Fact]
    public async Task Get_contacts_searches_names_without_case_or_diacritic_differences()
    {
        await CreateContactAsync(
            _client,
            "João da Silva",
            "joao@example.com",
            "11987654321");
        await CreateContactAsync(
            _client,
            "José da Silva",
            "jose@example.com",
            "21987654321");

        var response = await _client.GetAsync("/api/contacts?search=JOAO");
        var page = await response.Content.ReadFromJsonAsync<ContactPageResponse>();

        response.StatusCode.Should().Be(
            HttpStatusCode.OK,
            "response was {0}",
            await response.Content.ReadAsStringAsync());
        page!.Items.Should().ContainSingle().Which.Name.Should().Be("João da Silva");
    }

    [Fact]
    public async Task Get_contacts_honors_descending_name_sort()
    {
        await CreateContactAsync(_client, "Alpha Contact", "alpha@example.com", "11987654321");
        await CreateContactAsync(_client, "Zeta Contact", "zeta@example.com", "21987654321");

        var response = await _client.GetAsync(
            "/api/contacts?sortBy=name&sortDirection=desc");
        var page = await response.Content.ReadFromJsonAsync<ContactPageResponse>();

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        page!.Items.Select(contact => contact.Name)
            .Should().Equal("Zeta Contact", "Alpha Contact");
    }

    [Fact]
    public async Task Get_contacts_excludes_soft_deleted_contacts()
    {
        var contact = await CreateContactAsync(
            _client,
            "Deleted Contact",
            "deleted@example.com",
            "11987654321");
        var deleteResponse = await _client.DeleteAsync($"/api/contacts/{contact.Id}");
        var listResponse = await _client.GetAsync("/api/contacts");
        var page = await listResponse.Content.ReadFromJsonAsync<ContactPageResponse>();

        deleteResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);
        page!.TotalCount.Should().Be(0);
    }

    [Fact]
    public async Task User_cannot_list_or_read_another_users_contact()
    {
        var contact = await CreateContactAsync(
            _client,
            "Private Contact",
            "private@example.com",
            "11987654321");
        using var otherUserClient = _factory.CreateClient();
        await AuthenticateAsync(otherUserClient);

        var listResponse = await otherUserClient.GetAsync("/api/contacts");
        var detailResponse = await otherUserClient.GetAsync($"/api/contacts/{contact.Id}");
        var otherUserPage = await listResponse.Content.ReadFromJsonAsync<ContactPageResponse>();

        otherUserPage!.TotalCount.Should().Be(0);
        detailResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    private static async Task AuthenticateAsync(HttpClient client)
    {
        var response = await client.PostAsJsonAsync(
            "/api/auth/register",
            new
            {
                email = $"reader-{Guid.NewGuid():N}@example.com",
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
