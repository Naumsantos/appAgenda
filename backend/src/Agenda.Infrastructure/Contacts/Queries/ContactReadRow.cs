namespace Agenda.Infrastructure.Contacts.Queries;

internal sealed record ContactReadRow(
    Guid Id,
    string Name,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset UpdatedAtUtc);
