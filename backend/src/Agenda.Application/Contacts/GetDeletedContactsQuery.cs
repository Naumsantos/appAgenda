using Agenda.Application.Contacts.Queries;
using MediatR;

namespace Agenda.Application.Contacts;

public sealed record GetDeletedContactsQuery(int Page = 1, int PageSize = 10)
    : IRequest<ContactPageResponse>;
