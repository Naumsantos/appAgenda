using FluentValidation;

namespace Agenda.Application.Contacts;

public sealed class DeleteContactValidator : AbstractValidator<DeleteContactCommand>
{
    public DeleteContactValidator()
    {
        RuleFor(command => command.ContactId)
            .NotEmpty();
    }
}
