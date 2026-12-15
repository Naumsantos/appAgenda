using Agenda.Domain.Contacts;

namespace Agenda.Application.Contacts;

public interface IContactLifecycleRepository
{
    Task DeleteAsync(
        Guid userId,
        Guid contactId,
        DateTimeOffset deletedAtUtc,
        CancellationToken cancellationToken);

    Task<Contact> RestoreAsync(
        Guid userId,
        Guid contactId,
        DateTimeOffset restoredAtUtc,
        CancellationToken cancellationToken);
}
