using Agenda.Application.Common;
using Agenda.Domain.Contacts;
using Mapster;
using MediatR;

namespace Agenda.Application.Contacts;

public sealed class CreateContactHandler(
    ICurrentUser currentUser,
    IContactCommandRepository repository,
    TimeProvider timeProvider,
    TypeAdapterConfig mappingConfiguration)
    : IRequestHandler<CreateContactCommand, ContactResponse>
{
    public async Task<ContactResponse> Handle(
        CreateContactCommand command,
        CancellationToken cancellationToken)
    {
        var contact = Contact.Create(
            currentUser.UserId,
            command.Name,
            command.Emails,
            command.Phones,
            timeProvider.GetUtcNow());

        var createdContact = await repository.CreateAsync(contact, cancellationToken);
        return createdContact.Adapt<ContactResponse>(mappingConfiguration);
    }
}
