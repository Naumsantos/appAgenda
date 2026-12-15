using Agenda.Application.Common;
using Mapster;
using MediatR;

namespace Agenda.Application.Contacts;

public sealed class UpdateContactHandler(
    ICurrentUser currentUser,
    IContactUpdateRepository repository,
    TimeProvider timeProvider,
    TypeAdapterConfig mappingConfiguration)
    : IRequestHandler<UpdateContactCommand, ContactResponse>
{
    public async Task<ContactResponse> Handle(
        UpdateContactCommand command,
        CancellationToken cancellationToken)
    {
        var updatedContact = await repository.UpdateAsync(
            currentUser.UserId,
            command.ContactId,
            command.Name,
            command.Emails,
            command.Phones,
            timeProvider.GetUtcNow(),
            cancellationToken);

        return updatedContact.Adapt<ContactResponse>(mappingConfiguration);
    }
}
