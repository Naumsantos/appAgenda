using Agenda.Application.Common;
using MediatR;

namespace Agenda.Application.Contacts;

public sealed class DeleteContactHandler(
    ICurrentUser currentUser,
    IContactLifecycleRepository repository,
    TimeProvider timeProvider)
    : IRequestHandler<DeleteContactCommand>
{
    public Task Handle(
        DeleteContactCommand command,
        CancellationToken cancellationToken) =>
        repository.DeleteAsync(
            currentUser.UserId,
            command.ContactId,
            timeProvider.GetUtcNow(),
            cancellationToken);
}
