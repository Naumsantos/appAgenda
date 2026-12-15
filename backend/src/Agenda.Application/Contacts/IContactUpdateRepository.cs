using Agenda.Domain.Contacts;

namespace Agenda.Application.Contacts;

public interface IContactUpdateRepository
{
    Task<Contact> UpdateAsync(
        Guid userId,
        Guid contactId,
        string name,
        IReadOnlyList<string> emails,
        IReadOnlyList<string> phones,
        DateTimeOffset updatedAtUtc,
        CancellationToken cancellationToken);
}
