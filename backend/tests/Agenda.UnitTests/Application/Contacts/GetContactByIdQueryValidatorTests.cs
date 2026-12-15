using Agenda.Application.Contacts.Queries;
using FluentAssertions;

namespace Agenda.UnitTests.Application.Contacts;

public sealed class GetContactByIdQueryValidatorTests
{
    [Fact]
    public async Task Validate_rejects_an_empty_contact_id()
    {
        var result = await new GetContactByIdQueryValidator().ValidateAsync(
            new GetContactByIdQuery(Guid.Empty));

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public async Task Validate_accepts_a_non_empty_contact_id()
    {
        var result = await new GetContactByIdQueryValidator().ValidateAsync(
            new GetContactByIdQuery(Guid.NewGuid()));

        result.IsValid.Should().BeTrue();
    }
}
