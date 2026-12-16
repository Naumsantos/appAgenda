using Agenda.Application.Contacts;
using Agenda.Application.Contacts.Queries;
using Agenda.Infrastructure.Persistence;
using Dapper;

namespace Agenda.Infrastructure.Contacts.Queries;

public sealed class ContactReadRepository(IDbConnectionFactory connectionFactory)
    : IContactReadRepository
{
    private const string AccentCharacters = "áàâãäéêëíïóôõöúüç";
    private const string UnaccentedCharacters = "aaaaaeeeiioooouuc";
    private const string ActiveContactFilter =
        "\"DeletedAtUtc\" IS NULL AND \"MergedIntoContactId\" IS NULL";

    public async Task<ContactPageResponse> GetPageAsync(
        Guid userId,
        GetContactsQuery query,
        CancellationToken cancellationToken)
    {
        await using var connection =
            await connectionFactory.OpenConnectionAsync(cancellationToken);
        var search = string.IsNullOrWhiteSpace(query.Search) ? null : query.Search.Trim();
        var parameters = new
        {
            UserId = userId,
            Search = search,
            query.PageSize,
            Offset = (long)(query.Page - 1) * query.PageSize
        };
        var normalizedSearch = NormalizeForSearch("@Search");
        var normalizedName = NormalizeForSearch("c.\"Name\"");
        var normalizedEmail = NormalizeForSearch("e.\"NormalizedEmail\"");
        var filter = $"""
            FROM "Contacts" AS c
            WHERE c."UserId" = @UserId
              AND c.{ActiveContactFilter}
              AND (
                  @Search IS NULL
                  OR STRPOS({normalizedName}, {normalizedSearch}) > 0
                  OR EXISTS (
                      SELECT 1
                      FROM "ContactEmails" AS e
                      WHERE e."ContactId" = c."Id"
                        AND e."UserId" = @UserId
                        AND e."IsActive" = TRUE
                        AND STRPOS({normalizedEmail}, {normalizedSearch}) > 0
                  )
              )
            """;

        var totalCount = await connection.ExecuteScalarAsync<long>(
            new CommandDefinition(
                $"SELECT COUNT(*) {filter}",
                parameters,
                cancellationToken: cancellationToken));
        var orderBy = GetOrderBy(query.SortBy, query.SortDirection);
        var rows = (await connection.QueryAsync<ContactReadRow>(
            new CommandDefinition(
                $"""
                SELECT c."Id", c."Name", c."CreatedAtUtc", c."UpdatedAtUtc"
                {filter}
                ORDER BY {orderBy}
                LIMIT @PageSize OFFSET @Offset
                """,
                parameters,
                cancellationToken: cancellationToken))).AsList();

        var contacts = await ContactResponseLoader.LoadAsync(
            userId,
            rows,
            connection,
            activeValuesOnly: true,
            cancellationToken);
        var totalPages = totalCount == 0
            ? 0
            : (int)Math.Ceiling((double)totalCount / query.PageSize);

        return new ContactPageResponse(
            contacts,
            query.Page,
            query.PageSize,
            totalCount,
            totalPages);
    }

    public async Task<ContactResponse?> GetActiveByIdAsync(
        Guid userId,
        Guid contactId,
        CancellationToken cancellationToken)
    {
        await using var connection =
            await connectionFactory.OpenConnectionAsync(cancellationToken);
        var row = await connection.QuerySingleOrDefaultAsync<ContactReadRow>(
            new CommandDefinition(
                $"""
                SELECT "Id", "Name", "CreatedAtUtc", "UpdatedAtUtc"
                FROM "Contacts"
                WHERE "Id" = @ContactId
                  AND "UserId" = @UserId
                  AND {ActiveContactFilter}
                """,
                new { ContactId = contactId, UserId = userId },
                cancellationToken: cancellationToken));

        if (row is null)
        {
            return null;
        }

        var emails = await connection.QueryAsync<string>(
            new CommandDefinition(
                """
                SELECT "NormalizedEmail"
                FROM "ContactEmails"
                WHERE "ContactId" = @ContactId AND "UserId" = @UserId AND "IsActive" = TRUE
                ORDER BY "Id"
                """,
                new { ContactId = contactId, UserId = userId },
                cancellationToken: cancellationToken));
        var phones = await connection.QueryAsync<string>(
            new CommandDefinition(
                """
                SELECT "Digits"
                FROM "ContactPhones"
                WHERE "ContactId" = @ContactId AND "UserId" = @UserId AND "IsActive" = TRUE
                ORDER BY "Id"
                """,
                new { ContactId = contactId, UserId = userId },
                cancellationToken: cancellationToken));

        return new ContactResponse(
            row.Id,
            row.Name,
            emails.AsList(),
            phones.AsList(),
            row.CreatedAtUtcOffset,
            row.UpdatedAtUtcOffset);
    }

    private static string GetOrderBy(string sortBy, string sortDirection)
    {
        var direction = sortDirection == "desc" ? "DESC" : "ASC";
        var sortColumn = sortBy switch
        {
            "createdAt" => "\"CreatedAtUtc\"",
            _ => "\"NameKey\""
        };

        return $"c.{sortColumn} {direction}, c.\"Id\" ASC";
    }

    private static string NormalizeForSearch(string expression) =>
        $"TRANSLATE(LOWER({expression}), '{AccentCharacters}', '{UnaccentedCharacters}')";
}
