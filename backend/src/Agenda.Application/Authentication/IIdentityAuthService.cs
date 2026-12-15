namespace Agenda.Application.Authentication;

public interface IIdentityAuthService
{
    Task<IdentityRegistrationOutcome> RegisterAsync(
        string email,
        string password,
        CancellationToken cancellationToken);

    Task<Guid?> ValidateCredentialsAsync(
        string email,
        string password,
        CancellationToken cancellationToken);
}
