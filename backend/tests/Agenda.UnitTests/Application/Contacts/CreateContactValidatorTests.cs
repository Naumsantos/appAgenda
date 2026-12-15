using Agenda.Application.Contacts;
using FluentAssertions;

namespace Agenda.UnitTests.Application.Contacts;

public sealed class CreateContactValidatorTests
{
    private readonly CreateContactValidator _validator = new();

    [Fact]
    public async Task Validate_accepts_a_valid_contact_with_formatted_phone()
    {
        var result = await _validator.ValidateAsync(new CreateContactCommand(
            "Example Contact",
            ["person@example.com"],
            ["(11) 98765-4321"]));

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Validate_requires_a_name()
    {
        var result = await _validator.ValidateAsync(new CreateContactCommand(
            " ",
            ["person@example.com"],
            ["11987654321"]));

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(error => error.PropertyName == nameof(CreateContactCommand.Name));
    }

    [Fact]
    public async Task Validate_requires_at_least_one_email()
    {
        var result = await _validator.ValidateAsync(new CreateContactCommand(
            "Example Contact",
            [],
            ["11987654321"]));

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public async Task Validate_rejects_invalid_email()
    {
        var result = await _validator.ValidateAsync(new CreateContactCommand(
            "Example Contact",
            ["not-an-email"],
            ["11987654321"]));

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(error =>
            error.PropertyName.StartsWith(nameof(CreateContactCommand.Emails), StringComparison.Ordinal));
    }

    [Fact]
    public async Task Validate_requires_at_least_one_phone()
    {
        var result = await _validator.ValidateAsync(new CreateContactCommand(
            "Example Contact",
            ["person@example.com"],
            []));

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(error =>
            error.PropertyName.StartsWith(nameof(CreateContactCommand.Phones), StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("119876543")]
    [InlineData("11-98765-43A1")]
    [InlineData("+55 (11) 98765-4321")]
    public async Task Validate_rejects_missing_ddd_or_unsupported_phone_characters(string phone)
    {
        var result = await _validator.ValidateAsync(new CreateContactCommand(
            "Example Contact",
            ["person@example.com"],
            [phone]));

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(error =>
            error.PropertyName.StartsWith(nameof(CreateContactCommand.Phones), StringComparison.Ordinal));
    }
}
