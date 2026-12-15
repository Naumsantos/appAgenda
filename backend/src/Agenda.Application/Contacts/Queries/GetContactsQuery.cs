using MediatR;

namespace Agenda.Application.Contacts.Queries;

public sealed record GetContactsQuery(
    int Page = 1,
    int PageSize = 10,
    string? Search = null,
    string SortBy = "name",
    string SortDirection = "asc") : IRequest<ContactPageResponse>;
