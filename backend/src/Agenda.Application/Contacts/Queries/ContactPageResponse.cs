namespace Agenda.Application.Contacts.Queries;

public sealed record ContactPageResponse(
    IReadOnlyList<ContactResponse> Items,
    int Page,
    int PageSize,
    long TotalCount,
    int TotalPages);
