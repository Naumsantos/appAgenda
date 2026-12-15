using System.Text.RegularExpressions;

namespace Agenda.Domain.Contacts;

public sealed class ContactEmail
{
    private static readonly Regex EmailPattern = new(
        @"^[^@\s]+@[^@\s]+$",
        RegexOptions.CultureInvariant | RegexOptions.Compiled);

    private ContactEmail()
    {
    }

    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public Guid ContactId { get; private set; }
    public string NormalizedEmail { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }

    internal void SetActive(bool isActive) => IsActive = isActive;

    internal void MoveTo(Guid contactId)
    {
        ContactId = contactId;
        IsActive = true;
    }

    internal static ContactEmail Create(Guid contactId, Guid userId, string email)
    {
        ArgumentNullException.ThrowIfNull(email);
        var normalizedEmail = email.Trim().ToLowerInvariant();
        if (!EmailPattern.IsMatch(normalizedEmail))
        {
            throw new ArgumentException("The email address must be valid.", nameof(email));
        }

        return new ContactEmail
        {
            Id = Guid.NewGuid(),
            ContactId = contactId,
            UserId = userId,
            NormalizedEmail = normalizedEmail,
            IsActive = true
        };
    }
}
