using Agenda.Domain.Contacts;

namespace Agenda.Application.Contacts;

public interface IContactCommandRepository
{
    Task<Contact> CreateAsync(Contact contact, CancellationToken cancellationToken);
}
