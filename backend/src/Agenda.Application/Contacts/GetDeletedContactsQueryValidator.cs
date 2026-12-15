using FluentValidation;

namespace Agenda.Application.Contacts;

public sealed class GetDeletedContactsQueryValidator : AbstractValidator<GetDeletedContactsQuery>
{
    public GetDeletedContactsQueryValidator()
    {
        RuleFor(query => query.Page)
            .GreaterThanOrEqualTo(1);
        RuleFor(query => query.PageSize)
            .InclusiveBetween(1, 10);
    }
}
