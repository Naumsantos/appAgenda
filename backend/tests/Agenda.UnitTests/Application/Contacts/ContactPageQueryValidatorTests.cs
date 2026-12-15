using Agenda.Application.Contacts.Queries;
using FluentAssertions;

namespace Agenda.UnitTests.Application.Contacts;

public sealed class ContactPageQueryValidatorTests
{
    [Fact]
    public async Task Validate_accepts_defaults()
    {
        var result = await new ContactPageQueryValidator().ValidateAsync(
            new GetContactsQuery());

        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(1, 0)]
    [InlineData(1, 11)]
    public async Task Validate_rejects_page_outside_supported_range(int page, int pageSize)
    {
        var result = await new ContactPageQueryValidator().ValidateAsync(
            new GetContactsQuery(Page: page, PageSize: pageSize));

        result.IsValid.Should().BeFalse();
    }

    [Theory]
    [InlineData("name")]
    [InlineData("createdAt")]
    public async Task Validate_accepts_supported_sort_fields(string sortBy)
    {
        var result = await new ContactPageQueryValidator().ValidateAsync(
            new GetContactsQuery(SortBy: sortBy));

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Validate_rejects_unsupported_sort_field_or_direction()
    {
        var result = await new ContactPageQueryValidator().ValidateAsync(
            new GetContactsQuery(SortBy: "email", SortDirection: "up"));

        result.IsValid.Should().BeFalse();
    }
}
