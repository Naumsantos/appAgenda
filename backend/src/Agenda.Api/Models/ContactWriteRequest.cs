namespace Agenda.Api.Models;

public sealed record ContactWriteRequest(
    string Name,
    IReadOnlyList<string> Emails,
    IReadOnlyList<string> Phones);
