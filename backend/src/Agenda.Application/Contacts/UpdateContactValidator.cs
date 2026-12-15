using FluentValidation;

namespace Agenda.Application.Contacts;

public sealed class UpdateContactValidator : AbstractValidator<UpdateContactCommand>
{
    public UpdateContactValidator()
    {
        RuleFor(command => command.ContactId)
            .NotEmpty();
        RuleFor(command => command.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .Must(ContactWriteRules.IsValidName)
            .WithMessage("The name must contain between 3 and 100 characters.");
        RuleFor(command => command.Emails)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .Must(emails => emails.Count > 0)
            .WithMessage("At least one email is required.");
        RuleForEach(command => command.Emails)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .Must(ContactWriteRules.IsValidEmail)
            .WithMessage("Each email must have a valid format and be at most 256 characters.");
        RuleFor(command => command.Phones)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .Must(phones => phones.Count > 0)
            .WithMessage("At least one phone is required.");
        RuleForEach(command => command.Phones)
            .Must(ContactWriteRules.IsValidPhone)
            .WithMessage("Each phone must contain 10 or 11 digits and only supported formatting.");
    }
}
