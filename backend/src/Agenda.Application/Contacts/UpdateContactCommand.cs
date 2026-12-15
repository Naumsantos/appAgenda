using MediatR;

namespace Agenda.Application.Contacts;

public sealed record UpdateContactCommand(
    Guid ContactId,
    string Name,
    IReadOnlyList<string> Emails,
    IReadOnlyList<string> Phones) : IRequest<ContactResponse>;
