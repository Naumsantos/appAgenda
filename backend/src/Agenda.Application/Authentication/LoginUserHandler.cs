using Agenda.Application.Common;
using MediatR;

namespace Agenda.Application.Authentication;

public sealed class LoginUserHandler(
    IIdentityAuthService identityAuthService,
    IAccessTokenService accessTokenService)
    : IRequestHandler<LoginUserCommand, AuthenticationResponse>
{
    public async Task<AuthenticationResponse> Handle(
        LoginUserCommand command,
        CancellationToken cancellationToken)
    {
        var userId = await identityAuthService.ValidateCredentialsAsync(
            command.Email,
            command.Password,
            cancellationToken);

        if (userId is null)
        {
            throw new UnauthorizedAccessException();
        }

        var token = accessTokenService.Create(userId.Value);
        return new AuthenticationResponse(
            token.Value,
            "Bearer",
            token.ExpiresAtUtc,
            userId.Value);
    }
}
