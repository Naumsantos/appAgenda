using MediatR;

namespace Agenda.Application.Authentication;

public sealed record RegisterUserCommand(string Email, string Password)
    : IRequest<AuthenticationResponse>;
