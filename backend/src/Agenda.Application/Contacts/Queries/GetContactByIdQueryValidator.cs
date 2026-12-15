using FluentValidation;

namespace Agenda.Application.Contacts.Queries;

public sealed class GetContactByIdQueryValidator : AbstractValidator<GetContactByIdQuery>
{
    public GetContactByIdQueryValidator()
    {
        RuleFor(query => query.ContactId)
            .NotEmpty();
    }
}
