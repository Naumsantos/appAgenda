using Agenda.Application.Common;
using MediatR;

namespace Agenda.Application.Contacts.Queries;

public sealed class GetContactByIdHandler(
    ICurrentUser currentUser,
    IContactReadRepository repository)
    : IRequestHandler<GetContactByIdQuery, ContactResponse>
{
    public async Task<ContactResponse> Handle(
        GetContactByIdQuery query,
        CancellationToken cancellationToken)
    {
        return await repository.GetActiveByIdAsync(
                   currentUser.UserId,
                   query.ContactId,
                   cancellationToken)
               ?? throw new NotFoundException("Contact not found.");
    }
}
