using FluentValidation;

namespace Agenda.Application.Contacts.Queries;

public sealed class ContactPageQueryValidator : AbstractValidator<GetContactsQuery>
{
    public ContactPageQueryValidator()
    {
        RuleFor(query => query.Page)
            .GreaterThanOrEqualTo(1);
        RuleFor(query => query.PageSize)
            .InclusiveBetween(1, 10);
        RuleFor(query => query.SortBy)
            .Must(sortBy => sortBy is "name" or "createdAt")
            .WithMessage("SortBy must be 'name' or 'createdAt'.");
        RuleFor(query => query.SortDirection)
            .Must(direction => direction is "asc" or "desc")
            .WithMessage("SortDirection must be 'asc' or 'desc'.");
    }
}
