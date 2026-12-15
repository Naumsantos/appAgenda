using Agenda.Application.Contacts;
using Agenda.Application.Contacts.Queries;
using Agenda.Infrastructure.Persistence;
using Dapper;

namespace Agenda.Infrastructure.Contacts.Queries;

public sealed class DeletedContactReadRepository(IDbConnectionFactory connectionFactory)
    : IDeletedContactReadRepository
{
    public async Task<ContactPageResponse> GetPageAsync(
        Guid userId,
        GetDeletedContactsQuery query,
        CancellationToken cancellationToken)
    {
        await using var connection =
            await connectionFactory.OpenConnectionAsync(cancellationToken);
        const string filter = """
            FROM "Contacts"
            WHERE "UserId" = @UserId
              AND "DeletedAtUtc" IS NOT NULL
              AND "MergedIntoContactId" IS NULL
            """;
        var parameters = new
        {
            UserId = userId,
            query.PageSize,
            Offset = (long)(query.Page - 1) * query.PageSize
        };
        var totalCount = await connection.ExecuteScalarAsync<long>(
            new CommandDefinition(
                $"SELECT COUNT(*) {filter}",
                parameters,
                cancellationToken: cancellationToken));
        var rows = (await connection.QueryAsync<ContactReadRow>(
            new CommandDefinition(
                $"""
                SELECT "Id", "Name", "CreatedAtUtc", "UpdatedAtUtc"
                {filter}
                ORDER BY "DeletedAtUtc" DESC, "Id" ASC
                LIMIT @PageSize OFFSET @Offset
                """,
                parameters,
                cancellationToken: cancellationToken))).AsList();
        var items = await ContactResponseLoader.LoadAsync(
            userId,
            rows,
            connection,
            activeValuesOnly: false,
            cancellationToken);
        var totalPages = totalCount == 0
            ? 0
            : (int)Math.Ceiling((double)totalCount / query.PageSize);

        return new ContactPageResponse(
            items,
            query.Page,
            query.PageSize,
            totalCount,
            totalPages);
    }
}
