namespace Agenda.Application.Contacts.Queries;

public interface IContactReadRepository
{
    Task<ContactPageResponse> GetPageAsync(
        Guid userId,
        GetContactsQuery query,
        CancellationToken cancellationToken);

    Task<ContactResponse?> GetActiveByIdAsync(
        Guid userId,
        Guid contactId,
        CancellationToken cancellationToken);
}
