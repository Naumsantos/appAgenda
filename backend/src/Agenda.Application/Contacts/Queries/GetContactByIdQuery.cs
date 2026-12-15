using MediatR;

namespace Agenda.Application.Contacts.Queries;

public sealed record GetContactByIdQuery(Guid ContactId) : IRequest<ContactResponse>;
