using Agenda.Application.Common;
using Mapster;
using MediatR;

namespace Agenda.Application.Contacts;

public sealed class RestoreContactHandler(
    ICurrentUser currentUser,
    IContactLifecycleRepository repository,
    TimeProvider timeProvider,
    TypeAdapterConfig mappingConfiguration)
    : IRequestHandler<RestoreContactCommand, ContactResponse>
{
    public async Task<ContactResponse> Handle(
        RestoreContactCommand command,
        CancellationToken cancellationToken)
    {
        var restoredContact = await repository.RestoreAsync(
            currentUser.UserId,
            command.ContactId,
            timeProvider.GetUtcNow(),
            cancellationToken);

        return restoredContact.Adapt<ContactResponse>(mappingConfiguration);
    }
}
