namespace Agenda.Application.Authentication;

public sealed record IdentityRegistrationOutcome(
    IdentityRegistrationResult Result,
    Guid? UserId = null);
