using Agenda.Domain.Contacts;
using FluentAssertions;

namespace Agenda.UnitTests.Domain.Contacts;

public sealed class ContactLifecycleTests
{
    [Fact]
    public void SoftDelete_releases_values_and_updates_only_lifecycle_fields()
    {
        var createdAt = DateTimeOffset.UtcNow.AddDays(-1);
        var deletedAt = createdAt.AddHours(1);
        var contact = Contact.Create(
            Guid.NewGuid(),
            "Deleted Contact",
            ["person@example.com"],
            ["11987654321"],
            createdAt);

        contact.SoftDelete(deletedAt);

        contact.DeletedAtUtc.Should().Be(deletedAt);
        contact.UpdatedAtUtc.Should().Be(deletedAt);
        contact.CreatedAtUtc.Should().Be(createdAt);
        contact.Emails.Should().ContainSingle().Which.IsActive.Should().BeFalse();
        contact.Phones.Should().ContainSingle().Which.IsActive.Should().BeFalse();
    }

    [Fact]
    public void Restore_keeps_only_available_values_and_updates_timestamp()
    {
        var userId = Guid.NewGuid();
        var contact = CreateDeleted(
            userId,
            "Restored Contact",
            ["free@example.com", "assigned@example.com"],
            ["11987654321"]);
        var availableAt = DateTimeOffset.UtcNow;

        contact.Restore(
            availableAt,
            new HashSet<string>(["free@example.com"], StringComparer.Ordinal),
            new HashSet<string>(StringComparer.Ordinal));

        contact.DeletedAtUtc.Should().BeNull();
        contact.UpdatedAtUtc.Should().Be(availableAt);
        contact.Emails.Should().ContainSingle(email => email.IsActive)
            .Which.NormalizedEmail.Should().Be("free@example.com");
        contact.Phones.Should().AllSatisfy(phone => phone.IsActive.Should().BeFalse());
    }

    [Fact]
    public void Restore_allows_one_remaining_value_category()
    {
        var contact = CreateDeleted(
            Guid.NewGuid(),
            "Phone Only",
            ["assigned@example.com"],
            ["11987654321"]);

        contact.Restore(
            DateTimeOffset.UtcNow,
            new HashSet<string>(StringComparer.Ordinal),
            new HashSet<string>(["11987654321"], StringComparer.Ordinal));

        contact.DeletedAtUtc.Should().BeNull();
        contact.Emails.Should().AllSatisfy(email => email.IsActive.Should().BeFalse());
        contact.Phones.Should().ContainSingle().Which.IsActive.Should().BeTrue();
    }

    [Fact]
    public void Restore_rejects_empty_values_without_mutating_the_contact()
    {
        var contact = CreateDeleted(
            Guid.NewGuid(),
            "No Values",
            ["assigned@example.com"],
            ["11987654321"]);
        var originalUpdatedAt = contact.UpdatedAtUtc;

        var action = () => contact.Restore(
            DateTimeOffset.UtcNow,
            new HashSet<string>(StringComparer.Ordinal),
            new HashSet<string>(StringComparer.Ordinal));

        action.Should().Throw<InvalidOperationException>();
        contact.DeletedAtUtc.Should().NotBeNull();
        contact.UpdatedAtUtc.Should().Be(originalUpdatedAt);
        contact.Emails.Should().AllSatisfy(email => email.IsActive.Should().BeFalse());
    }

    [Fact]
    public void MergeInto_transfers_available_values_and_keeps_conflicts_inactive()
    {
        var userId = Guid.NewGuid();
        var source = CreateDeleted(
            userId,
            "Same Name",
            ["shared@example.com", "transfer@example.com"],
            ["21987654321"]);
        var target = Contact.Create(
            userId,
            "Same Name",
            ["shared@example.com"],
            ["11987654321"],
            DateTimeOffset.UtcNow.AddDays(-2));
        var mergedAt = DateTimeOffset.UtcNow;

        source.MergeInto(
            target,
            new HashSet<string>(
                ["shared@example.com", "transfer@example.com"],
                StringComparer.Ordinal),
            new HashSet<string>(["21987654321"], StringComparer.Ordinal),
            mergedAt);

        source.MergedIntoContactId.Should().Be(target.Id);
        source.DeletedAtUtc.Should().NotBeNull();
        source.UpdatedAtUtc.Should().Be(mergedAt);
        source.Emails.Should().ContainSingle()
            .Which.NormalizedEmail.Should().Be("shared@example.com");
        source.Emails.Should().OnlyContain(email => !email.IsActive);
        target.Emails.Select(email => email.NormalizedEmail)
            .Should().BeEquivalentTo("shared@example.com", "transfer@example.com");
        target.Phones.Select(phone => phone.Digits)
            .Should().BeEquivalentTo("11987654321", "21987654321");
        target.UpdatedAtUtc.Should().Be(mergedAt);
    }

    [Fact]
    public void MergeInto_allows_no_transferable_values()
    {
        var userId = Guid.NewGuid();
        var source = CreateDeleted(
            userId,
            "Same Name",
            ["shared@example.com"],
            ["11987654321"]);
        var target = Contact.Create(
            userId,
            "Same Name",
            ["shared@example.com"],
            ["11987654321"],
            DateTimeOffset.UtcNow.AddDays(-2));

        source.MergeInto(
            target,
            new HashSet<string>(StringComparer.Ordinal),
            new HashSet<string>(StringComparer.Ordinal),
            DateTimeOffset.UtcNow);

        source.MergedIntoContactId.Should().Be(target.Id);
        target.Emails.Should().ContainSingle();
        target.Phones.Should().ContainSingle();
    }

    [Fact]
    public void Merged_source_cannot_be_restored_again()
    {
        var userId = Guid.NewGuid();
        var source = CreateDeleted(
            userId,
            "Same Name",
            ["person@example.com"],
            ["11987654321"]);
        var target = Contact.Create(
            userId,
            "Same Name",
            ["other@example.com"],
            ["21987654321"],
            DateTimeOffset.UtcNow);
        source.MergeInto(
            target,
            new HashSet<string>(StringComparer.Ordinal),
            new HashSet<string>(StringComparer.Ordinal),
            DateTimeOffset.UtcNow);

        var action = () => source.Restore(
            DateTimeOffset.UtcNow,
            new HashSet<string>(["person@example.com"], StringComparer.Ordinal),
            new HashSet<string>(["11987654321"], StringComparer.Ordinal));

        action.Should().Throw<InvalidOperationException>();
    }

    private static Contact CreateDeleted(
        Guid userId,
        string name,
        string[] emails,
        string[] phones)
    {
        var contact = Contact.Create(
            userId,
            name,
            emails,
            phones,
            DateTimeOffset.UtcNow.AddDays(-1));
        contact.SoftDelete(DateTimeOffset.UtcNow);
        return contact;
    }
}
