using FluentValidation;

namespace Agenda.Application.Authentication;

public sealed class RegisterUserValidator : AbstractValidator<RegisterUserCommand>
{
    public RegisterUserValidator()
    {
        RuleFor(command => command.Email)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(256);
        RuleFor(command => command.Password)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .MinimumLength(8)
            .Must(password => password.Any(char.IsDigit))
            .WithMessage("The password must contain a digit.")
            .Must(password => password.Any(char.IsLower))
            .WithMessage("The password must contain a lowercase letter.")
            .Must(password => password.Any(char.IsUpper))
            .WithMessage("The password must contain an uppercase letter.")
            .Must(password => password.Any(character => !char.IsLetterOrDigit(character)))
            .WithMessage("The password must contain a symbol.");
    }
}
