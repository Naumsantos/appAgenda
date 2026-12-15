namespace Agenda.Application.Contacts;

public sealed record ContactResponse(
    Guid Id,
    string Name,
    IReadOnlyList<string> Emails,
    IReadOnlyList<string> Phones,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset UpdatedAtUtc);
