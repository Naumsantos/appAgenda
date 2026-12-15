using System.Text;

namespace Agenda.Domain.Contacts;

public sealed class Contact
{
    private readonly List<ContactEmail> _emails = [];
    private readonly List<ContactPhone> _phones = [];

    private Contact()
    {
    }

    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string NameKey { get; private set; } = string.Empty;
    public DateTimeOffset CreatedAtUtc { get; private set; }
    public DateTimeOffset UpdatedAtUtc { get; private set; }
    public DateTimeOffset? DeletedAtUtc { get; private set; }
    public Guid? MergedIntoContactId { get; private set; }
    public IReadOnlyCollection<ContactEmail> Emails => _emails;
    public IReadOnlyCollection<ContactPhone> Phones => _phones;

    public static Contact Create(
        Guid userId,
        string name,
        IEnumerable<string> emails,
        IEnumerable<string> phones,
        DateTimeOffset createdAtUtc)
    {
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(emails);
        ArgumentNullException.ThrowIfNull(phones);

        if (userId == Guid.Empty)
        {
            throw new ArgumentException("A contact must have an owner.", nameof(userId));
        }

        var trimmedName = NormalizeName(name);

        var contact = new Contact
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Name = trimmedName,
            NameKey = CreateNameKey(trimmedName),
            CreatedAtUtc = createdAtUtc,
            UpdatedAtUtc = createdAtUtc
        };

        contact._emails.AddRange(CreateEmails(contact.Id, userId, emails));
        contact._phones.AddRange(CreatePhones(contact.Id, userId, phones));

        return contact;
    }

    public void ReplaceDetails(
        string name,
        IEnumerable<string> emails,
        IEnumerable<string> phones,
        DateTimeOffset updatedAtUtc)
    {
        ArgumentNullException.ThrowIfNull(emails);
        ArgumentNullException.ThrowIfNull(phones);

        if (DeletedAtUtc.HasValue || MergedIntoContactId.HasValue)
        {
            throw new InvalidOperationException("An inactive contact cannot be edited.");
        }

        var trimmedName = NormalizeName(name);
        var replacementEmails = CreateEmails(Id, UserId, emails);
        var replacementPhones = CreatePhones(Id, UserId, phones);

        Name = trimmedName;
        NameKey = CreateNameKey(trimmedName);
        _emails.Clear();
        _emails.AddRange(replacementEmails);
        _phones.Clear();
        _phones.AddRange(replacementPhones);
        UpdatedAtUtc = updatedAtUtc;
    }

    public void SoftDelete(DateTimeOffset deletedAtUtc)
    {
        EnsureActive();
        DeletedAtUtc = deletedAtUtc;
        UpdatedAtUtc = deletedAtUtc;
        foreach (var email in _emails)
        {
            email.SetActive(false);
        }

        foreach (var phone in _phones)
        {
            phone.SetActive(false);
        }
    }

    public void Restore(
        DateTimeOffset restoredAtUtc,
        IReadOnlySet<string> availableEmails,
        IReadOnlySet<string> availablePhones)
    {
        ArgumentNullException.ThrowIfNull(availableEmails);
        ArgumentNullException.ThrowIfNull(availablePhones);
        EnsureRestorable();

        var emailsToActivate = _emails
            .Where(email => availableEmails.Contains(email.NormalizedEmail))
            .ToArray();
        var phonesToActivate = _phones
            .Where(phone => availablePhones.Contains(phone.Digits))
            .ToArray();
        if (emailsToActivate.Length == 0 && phonesToActivate.Length == 0)
        {
            throw new InvalidOperationException(
                "At least one unassigned email or phone is required to restore a contact.");
        }

        foreach (var email in _emails)
        {
            email.SetActive(emailsToActivate.Contains(email));
        }

        foreach (var phone in _phones)
        {
            phone.SetActive(phonesToActivate.Contains(phone));
        }

        DeletedAtUtc = null;
        UpdatedAtUtc = restoredAtUtc;
    }

    public void MergeInto(
        Contact target,
        IReadOnlySet<string> transferableEmails,
        IReadOnlySet<string> transferablePhones,
        DateTimeOffset mergedAtUtc)
    {
        ArgumentNullException.ThrowIfNull(target);
        ArgumentNullException.ThrowIfNull(transferableEmails);
        ArgumentNullException.ThrowIfNull(transferablePhones);
        EnsureRestorable();
        if (target.Id == Id ||
            target.UserId != UserId ||
            target.DeletedAtUtc.HasValue ||
            target.MergedIntoContactId.HasValue ||
            !string.Equals(target.NameKey, NameKey, StringComparison.Ordinal))
        {
            throw new InvalidOperationException("The merge target must be an active same-name contact.");
        }

        var emailsToMove = _emails
            .Where(email =>
                transferableEmails.Contains(email.NormalizedEmail) &&
                target._emails.All(existing =>
                    !existing.IsActive ||
                    !string.Equals(
                        existing.NormalizedEmail,
                        email.NormalizedEmail,
                        StringComparison.Ordinal)))
            .ToArray();
        var phonesToMove = _phones
            .Where(phone =>
                transferablePhones.Contains(phone.Digits) &&
                target._phones.All(existing =>
                    !existing.IsActive ||
                    !string.Equals(existing.Digits, phone.Digits, StringComparison.Ordinal)))
            .ToArray();

        foreach (var email in emailsToMove)
        {
            _emails.Remove(email);
            email.MoveTo(target.Id);
            target._emails.Add(email);
        }

        foreach (var phone in phonesToMove)
        {
            _phones.Remove(phone);
            phone.MoveTo(target.Id);
            target._phones.Add(phone);
        }

        foreach (var email in _emails)
        {
            email.SetActive(false);
        }

        foreach (var phone in _phones)
        {
            phone.SetActive(false);
        }

        MergedIntoContactId = target.Id;
        UpdatedAtUtc = mergedAtUtc;
        target.UpdatedAtUtc = mergedAtUtc;
    }

    private void EnsureActive()
    {
        if (DeletedAtUtc.HasValue || MergedIntoContactId.HasValue)
        {
            throw new InvalidOperationException("An inactive contact cannot be deleted.");
        }
    }

    private void EnsureRestorable()
    {
        if (!DeletedAtUtc.HasValue || MergedIntoContactId.HasValue)
        {
            throw new InvalidOperationException("Only a deleted, unmerged contact can be restored.");
        }
    }

    private static string NormalizeName(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        var trimmedName = name.Trim();
        if (trimmedName.Length is < 3 or > 100)
        {
            throw new ArgumentException(
                "A contact name must contain between 3 and 100 characters.",
                nameof(name));
        }

        return trimmedName;
    }

    private static string CreateNameKey(string name) =>
        name.Normalize(NormalizationForm.FormC).ToUpperInvariant();

    private static List<ContactEmail> CreateEmails(
        Guid contactId,
        Guid userId,
        IEnumerable<string> emails)
    {
        var values = new List<ContactEmail>();
        foreach (var email in emails)
        {
            var value = ContactEmail.Create(contactId, userId, email);
            if (values.All(existing => !string.Equals(
                    existing.NormalizedEmail,
                    value.NormalizedEmail,
                    StringComparison.Ordinal)))
            {
                values.Add(value);
            }
        }

        if (values.Count == 0)
        {
            throw new ArgumentException("A contact must have at least one email.", nameof(emails));
        }

        return values;
    }

    private static List<ContactPhone> CreatePhones(
        Guid contactId,
        Guid userId,
        IEnumerable<string> phones)
    {
        var values = new List<ContactPhone>();
        foreach (var phone in phones)
        {
            var value = ContactPhone.Create(contactId, userId, phone);
            if (values.All(existing => !string.Equals(
                    existing.Digits,
                    value.Digits,
                    StringComparison.Ordinal)))
            {
                values.Add(value);
            }
        }

        if (values.Count == 0)
        {
            throw new ArgumentException("A contact must have at least one phone.", nameof(phones));
        }

        return values;
    }
}
