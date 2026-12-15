using Agenda.Domain.Contacts;
using FluentAssertions;

namespace Agenda.UnitTests.Domain.Contacts;

public sealed class ContactCreationTests
{
    [Fact]
    public void Create_trims_name_and_builds_case_insensitive_accent_sensitive_key()
    {
        var contact = Create("  João da Silva  ");

        contact.Name.Should().Be("João da Silva");
        contact.NameKey.Should().Be("JOÃO DA SILVA");
        Contact.Create(
                Guid.NewGuid(),
                "JOÃO DA SILVA",
                ["other@example.com"],
                ["11987654321"],
                DateTimeOffset.UtcNow)
            .NameKey.Should().Be(contact.NameKey);
        Contact.Create(
                Guid.NewGuid(),
                "Joao da Silva",
                ["other@example.com"],
                ["11987654321"],
                DateTimeOffset.UtcNow)
            .NameKey.Should().NotBe(contact.NameKey);
    }

    [Theory]
    [InlineData("  ab  ")]
    [InlineData("  ")]
    public void Create_rejects_names_shorter_than_three_characters_after_trimming(string name)
    {
        var action = () => Contact.Create(
            Guid.NewGuid(),
            name,
            ["person@example.com"],
            ["11987654321"],
            DateTimeOffset.UtcNow);

        action.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Create_rejects_names_longer_than_one_hundred_characters()
    {
        var action = () => Contact.Create(
            Guid.NewGuid(),
            new string('a', 101),
            ["person@example.com"],
            ["11987654321"],
            DateTimeOffset.UtcNow);

        action.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Create_normalizes_email_and_phone_values()
    {
        var contact = Create(
            "Example Contact",
            [" Person@Example.com "],
            ["(11) 98765-4321"]);

        contact.Emails.Should().ContainSingle()
            .Which.NormalizedEmail.Should().Be("person@example.com");
        contact.Phones.Should().ContainSingle()
            .Which.Digits.Should().Be("11987654321");
        contact.CreatedAtUtc.Should().Be(contact.UpdatedAtUtc);
    }

    [Theory]
    [InlineData("119876543")]
    [InlineData("119876543210")]
    [InlineData("11-98765-43A1")]
    public void Create_rejects_phone_values_with_invalid_digits_or_format(string phone)
    {
        var action = () => Create("Example Contact", ["person@example.com"], [phone]);

        action.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Create_deduplicates_equivalent_values_within_the_contact()
    {
        var contact = Create(
            "Example Contact",
            ["person@example.com", " PERSON@example.com "],
            ["(11) 98765-4321", "11987654321"]);

        contact.Emails.Should().ContainSingle();
        contact.Phones.Should().ContainSingle();
    }

    private static Contact Create(
        string name,
        IReadOnlyCollection<string>? emails = null,
        IReadOnlyCollection<string>? phones = null) =>
        Contact.Create(
            Guid.NewGuid(),
            name,
            emails ?? ["person@example.com"],
            phones ?? ["11987654321"],
            DateTimeOffset.UtcNow);
}
