using Agenda.Application.Authentication;
using FluentAssertions;

namespace Agenda.UnitTests.Application.Authentication;

public sealed class AuthenticationValidatorTests
{
    [Fact]
    public async Task RegisterValidator_accepts_valid_email_and_password()
    {
        var result = await new RegisterUserValidator().ValidateAsync(
            new RegisterUserCommand("person@example.com", "Str0ng!Pass"));

        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("", "Str0ng!Pass")]
    [InlineData("invalid-email", "Str0ng!Pass")]
    [InlineData("person@example.com", "")]
    [InlineData("person@example.com", "weak")]
    [InlineData("person@example.com", "lowercase123!")]
    [InlineData("person@example.com", "Uppercase!")]
    [InlineData("person@example.com", "NoSymbols123")]
    [InlineData("person@example.com", "NoDigit!")]
    public async Task RegisterValidator_rejects_missing_or_invalid_fields(
        string email,
        string password)
    {
        var result = await new RegisterUserValidator().ValidateAsync(
            new RegisterUserCommand(email, password));

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public async Task RegisterValidator_errors_do_not_echo_password()
    {
        const string password = "PrivatePassword123!";
        var result = await new RegisterUserValidator().ValidateAsync(
            new RegisterUserCommand("invalid-email", password));

        result.Errors.Should().NotContain(error => error.ErrorMessage.Contains(password));
    }

    [Fact]
    public async Task LoginValidator_accepts_valid_credentials()
    {
        var result = await new LoginUserValidator().ValidateAsync(
            new LoginUserCommand("person@example.com", "Str0ng!Pass"));

        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("", "Str0ng!Pass")]
    [InlineData("invalid-email", "Str0ng!Pass")]
    [InlineData("person@example.com", "")]
    public async Task LoginValidator_rejects_missing_or_invalid_fields(
        string email,
        string password)
    {
        var result = await new LoginUserValidator().ValidateAsync(
            new LoginUserCommand(email, password));

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public async Task LoginValidator_errors_do_not_echo_password()
    {
        const string password = "PrivatePassword123!";
        var result = await new LoginUserValidator().ValidateAsync(
            new LoginUserCommand("invalid-email", password));

        result.Errors.Should().NotContain(error => error.ErrorMessage.Contains(password));
    }

    [Fact]
    public async Task LoginValidator_does_not_apply_registration_password_policy()
    {
        var result = await new LoginUserValidator().ValidateAsync(
            new LoginUserCommand("person@example.com", "legacy"));

        result.IsValid.Should().BeTrue();
    }
}
