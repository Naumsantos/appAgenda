using Agenda.Application.Contacts;
using FluentAssertions;

namespace Agenda.UnitTests.Application.Contacts;

public sealed class UpdateContactValidatorTests
{
    private readonly UpdateContactValidator _validator = new();

    [Fact]
    public async Task Validate_rejects_an_empty_route_contact_id()
    {
        var result = await _validator.ValidateAsync(new UpdateContactCommand(
            Guid.Empty,
            "Example Contact",
            ["person@example.com"],
            ["11987654321"]));

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public async Task Validate_requires_at_least_one_email_and_phone()
    {
        var missingEmail = await _validator.ValidateAsync(new UpdateContactCommand(
            Guid.NewGuid(),
            "Example Contact",
            [],
            ["11987654321"]));
        var missingPhone = await _validator.ValidateAsync(new UpdateContactCommand(
            Guid.NewGuid(),
            "Example Contact",
            ["person@example.com"],
            []));

        missingEmail.IsValid.Should().BeFalse();
        missingPhone.IsValid.Should().BeFalse();
    }

    [Fact]
    public async Task Validate_accepts_valid_replacement_values()
    {
        var result = await _validator.ValidateAsync(new UpdateContactCommand(
            Guid.NewGuid(),
            "Example Contact",
            ["person@example.com"],
            ["(11) 98765-4321"]));

        result.IsValid.Should().BeTrue();
    }
}
