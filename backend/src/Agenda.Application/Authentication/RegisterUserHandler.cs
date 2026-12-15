using Agenda.Application.Common;
using FluentValidation;
using FluentValidation.Results;
using MediatR;

namespace Agenda.Application.Authentication;

public sealed class RegisterUserHandler(
    IIdentityAuthService identityAuthService,
    IAccessTokenService accessTokenService)
    : IRequestHandler<RegisterUserCommand, AuthenticationResponse>
{
    public async Task<AuthenticationResponse> Handle(
        RegisterUserCommand command,
        CancellationToken cancellationToken)
    {
        var outcome = await identityAuthService.RegisterAsync(
            command.Email,
            command.Password,
            cancellationToken);

        switch (outcome.Result)
        {
            case IdentityRegistrationResult.EmailAlreadyExists:
                throw new ConflictException("An account with this email already exists.", "email");
            case IdentityRegistrationResult.PasswordRejected:
                throw new ValidationException(
                [
                    new ValidationFailure(
                        nameof(command.Password),
                        "The password does not meet the security requirements.")
                ]);
            case IdentityRegistrationResult.Failed:
                throw new InvalidOperationException("Account registration failed.");
        }

        if (outcome.UserId is null)
        {
            throw new InvalidOperationException("The newly created account could not be loaded.");
        }

        var token = accessTokenService.Create(outcome.UserId.Value);
        return new AuthenticationResponse(
            token.Value,
            "Bearer",
            token.ExpiresAtUtc,
            outcome.UserId.Value);
    }
}
