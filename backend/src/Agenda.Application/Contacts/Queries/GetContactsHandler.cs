using Agenda.Application.Common;
using MediatR;

namespace Agenda.Application.Contacts.Queries;

public sealed class GetContactsHandler(
    ICurrentUser currentUser,
    IContactReadRepository repository)
    : IRequestHandler<GetContactsQuery, ContactPageResponse>
{
    public Task<ContactPageResponse> Handle(
        GetContactsQuery query,
        CancellationToken cancellationToken) =>
        repository.GetPageAsync(currentUser.UserId, query, cancellationToken);
}
