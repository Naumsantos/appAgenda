using Agenda.Application.Contacts;
using FluentAssertions;

namespace Agenda.UnitTests.Application.Contacts;

public sealed class GetDeletedContactsQueryValidatorTests
{
    private readonly GetDeletedContactsQueryValidator _validator = new();

    [Theory]
    [InlineData(0, 10)]
    [InlineData(1, 0)]
    [InlineData(1, 11)]
    public async Task Validate_rejects_out_of_range_pagination(int page, int pageSize)
    {
        var result = await _validator.ValidateAsync(new GetDeletedContactsQuery(page, pageSize));

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public async Task Validate_accepts_page_size_within_the_allowed_range()
    {
        var result = await _validator.ValidateAsync(new GetDeletedContactsQuery(1, 10));

        result.IsValid.Should().BeTrue();
    }
}
