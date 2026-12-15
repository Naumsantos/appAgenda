using Agenda.Application.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Agenda.Infrastructure.Identity;

public sealed class IdentityAuthService(
    UserManager<ApplicationUser> userManager) : IIdentityAuthService
{
    public async Task<IdentityRegistrationOutcome> RegisterAsync(
        string email,
        string password,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var normalizedEmail = email.Trim();
        var user = new ApplicationUser
        {
            Email = normalizedEmail,
            UserName = normalizedEmail,
            CreatedAtUtc = DateTimeOffset.UtcNow
        };

        try
        {
            var result = await userManager.CreateAsync(user, password);
            if (result.Succeeded)
            {
                return new IdentityRegistrationOutcome(
                    IdentityRegistrationResult.Created,
                    user.Id);
            }

            if (result.Errors.Any(error =>
                    error.Code is "DuplicateEmail" or "DuplicateUserName"))
            {
                return new IdentityRegistrationOutcome(
                    IdentityRegistrationResult.EmailAlreadyExists);
            }

            var passwordWasRejected = result.Errors.Any(error =>
                error.Code.StartsWith("Password", StringComparison.Ordinal));
            return new IdentityRegistrationOutcome(passwordWasRejected
                ? IdentityRegistrationResult.PasswordRejected
                : IdentityRegistrationResult.Failed);
        }
        catch (DbUpdateException exception) when (IsEmailUniqueViolation(exception))
        {
            return new IdentityRegistrationOutcome(
                IdentityRegistrationResult.EmailAlreadyExists);
        }
    }

    public async Task<Guid?> ValidateCredentialsAsync(
        string email,
        string password,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = await userManager.FindByEmailAsync(email.Trim());

        return user is not null && await userManager.CheckPasswordAsync(user, password)
            ? user.Id
            : null;
    }

    private static bool IsEmailUniqueViolation(DbUpdateException exception) =>
        exception.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation,
            ConstraintName: "EmailIndex" or "UserNameIndex"
        };
}
