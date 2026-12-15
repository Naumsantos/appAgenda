using MediatR;

namespace Agenda.Application.Contacts;

public sealed record RestoreContactCommand(Guid ContactId) : IRequest<ContactResponse>;
