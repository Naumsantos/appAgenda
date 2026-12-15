using MediatR;

namespace Agenda.Application.Authentication;

public sealed record LoginUserCommand(string Email, string Password)
    : IRequest<AuthenticationResponse>;
