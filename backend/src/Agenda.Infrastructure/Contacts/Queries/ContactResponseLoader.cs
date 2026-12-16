using Agenda.Application.Contacts;
using Dapper;
using System.Data.Common;

namespace Agenda.Infrastructure.Contacts.Queries;

internal static class ContactResponseLoader
{
    public static async Task<IReadOnlyList<ContactResponse>> LoadAsync(
        Guid userId,
        IReadOnlyList<ContactReadRow> rows,
        DbConnection connection,
        bool activeValuesOnly,
        CancellationToken cancellationToken)
    {
        if (rows.Count == 0)
        {
            return [];
        }

        var activeFilter = activeValuesOnly ? "AND \"IsActive\" = TRUE" : "";
        var contactIds = rows.Select(row => row.Id).ToArray();
        var emails = await connection.QueryAsync<ContactValueRow>(
            new CommandDefinition(
                $"""
                SELECT "ContactId", "NormalizedEmail" AS "Value"
                FROM "ContactEmails"
                WHERE "UserId" = @UserId
                  AND "ContactId" = ANY(@ContactIds)
                  {activeFilter}
                ORDER BY "ContactId", "Id"
                """,
                new { UserId = userId, ContactIds = contactIds },
                cancellationToken: cancellationToken));
        var phones = await connection.QueryAsync<ContactValueRow>(
            new CommandDefinition(
                $"""
                SELECT "ContactId", "Digits" AS "Value"
                FROM "ContactPhones"
                WHERE "UserId" = @UserId
                  AND "ContactId" = ANY(@ContactIds)
                  {activeFilter}
                ORDER BY "ContactId", "Id"
                """,
                new { UserId = userId, ContactIds = contactIds },
                cancellationToken: cancellationToken));
        var emailsByContact = emails
            .GroupBy(value => value.ContactId)
            .ToDictionary(group => group.Key, group => (IReadOnlyList<string>)group
                .Select(value => value.Value)
                .ToArray());
        var phonesByContact = phones
            .GroupBy(value => value.ContactId)
            .ToDictionary(group => group.Key, group => (IReadOnlyList<string>)group
                .Select(value => value.Value)
                .ToArray());

        return rows.Select(row => new ContactResponse(
                row.Id,
                row.Name,
                emailsByContact.GetValueOrDefault(row.Id, []),
                phonesByContact.GetValueOrDefault(row.Id, []),
                row.CreatedAtUtcOffset,
                row.UpdatedAtUtcOffset))
            .ToArray();
    }

    private sealed record ContactValueRow(Guid ContactId, string Value);
}
