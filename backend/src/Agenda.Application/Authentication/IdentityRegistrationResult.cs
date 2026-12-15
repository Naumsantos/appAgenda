namespace Agenda.Application.Authentication;

public enum IdentityRegistrationResult
{
    Created,
    EmailAlreadyExists,
    PasswordRejected,
    Failed
}
