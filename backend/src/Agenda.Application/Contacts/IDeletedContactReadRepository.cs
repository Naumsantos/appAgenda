using Agenda.Application.Contacts.Queries;

namespace Agenda.Application.Contacts;

public interface IDeletedContactReadRepository
{
    Task<ContactPageResponse> GetPageAsync(
        Guid userId,
        GetDeletedContactsQuery query,
        CancellationToken cancellationToken);
}
