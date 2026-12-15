using Agenda.Domain.Contacts;
using FluentAssertions;

namespace Agenda.UnitTests.Domain.Contacts;

public sealed class ContactUpdateTests
{
    [Fact]
    public void ReplaceDetails_replaces_values_and_updates_modification_time()
    {
        var createdAt = new DateTimeOffset(2026, 12, 1, 10, 0, 0, TimeSpan.Zero);
        var updatedAt = createdAt.AddMinutes(5);
        var contact = Contact.Create(
            Guid.NewGuid(),
            "Joao Example",
            ["old@example.com"],
            ["11987654321"],
            createdAt);

        contact.ReplaceDetails(
            "  João Example  ",
            [" New@Example.com "],
            ["(21) 98765-4321"],
            updatedAt);

        contact.Name.Should().Be("João Example");
        contact.NameKey.Should().Be("JOÃO EXAMPLE");
        contact.Emails.Should().ContainSingle()
            .Which.NormalizedEmail.Should().Be("new@example.com");
        contact.Phones.Should().ContainSingle()
            .Which.Digits.Should().Be("21987654321");
        contact.CreatedAtUtc.Should().Be(createdAt);
        contact.UpdatedAtUtc.Should().Be(updatedAt);
    }

    [Fact]
    public void ReplaceDetails_leaves_existing_values_unchanged_when_replacement_is_invalid()
    {
        var contact = Contact.Create(
            Guid.NewGuid(),
            "Existing Contact",
            ["existing@example.com"],
            ["11987654321"],
            DateTimeOffset.UtcNow);
        var originalUpdatedAt = contact.UpdatedAtUtc;

        var action = () => contact.ReplaceDetails(
            "Replacement Contact",
            ["replacement@example.com"],
            [],
            originalUpdatedAt.AddMinutes(1));

        action.Should().Throw<ArgumentException>();
        contact.Name.Should().Be("Existing Contact");
        contact.Emails.Should().ContainSingle()
            .Which.NormalizedEmail.Should().Be("existing@example.com");
        contact.Phones.Should().ContainSingle()
            .Which.Digits.Should().Be("11987654321");
        contact.UpdatedAtUtc.Should().Be(originalUpdatedAt);
    }
}
