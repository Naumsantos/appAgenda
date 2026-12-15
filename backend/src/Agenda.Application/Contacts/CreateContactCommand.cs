using MediatR;

namespace Agenda.Application.Contacts;

public sealed record CreateContactCommand(
    string Name,
    IReadOnlyList<string> Emails,
    IReadOnlyList<string> Phones) : IRequest<ContactResponse>;
