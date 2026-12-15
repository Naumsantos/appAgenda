using FluentValidation;

namespace Agenda.Application.Contacts;

public sealed class RestoreContactValidator : AbstractValidator<RestoreContactCommand>
{
    public RestoreContactValidator()
    {
        RuleFor(command => command.ContactId)
            .NotEmpty();
    }
}
