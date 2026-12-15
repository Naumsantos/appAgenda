using Agenda.Application.Common;
using Agenda.Application.Contacts.Queries;
using MediatR;

namespace Agenda.Application.Contacts;

public sealed class GetDeletedContactsHandler(
    ICurrentUser currentUser,
    IDeletedContactReadRepository repository)
    : IRequestHandler<GetDeletedContactsQuery, ContactPageResponse>
{
    public Task<ContactPageResponse> Handle(
        GetDeletedContactsQuery query,
        CancellationToken cancellationToken) =>
        repository.GetPageAsync(currentUser.UserId, query, cancellationToken);
}
