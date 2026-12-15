using MediatR;

namespace Agenda.Application.Contacts;

public sealed record DeleteContactCommand(Guid ContactId) : IRequest;
