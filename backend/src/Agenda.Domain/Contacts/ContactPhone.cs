namespace Agenda.Domain.Contacts;

public sealed class ContactPhone
{
    private ContactPhone()
    {
    }

    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public Guid ContactId { get; private set; }
    public string Digits { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }

    internal void SetActive(bool isActive) => IsActive = isActive;

    internal void MoveTo(Guid contactId)
    {
        ContactId = contactId;
        IsActive = true;
    }

    internal static ContactPhone Create(Guid contactId, Guid userId, string phone)
    {
        ArgumentNullException.ThrowIfNull(phone);
        if (phone.Any(character =>
                !char.IsAsciiDigit(character) && character is not ('(' or ')' or '-' or ' ')))
        {
            throw new ArgumentException(
                "Phone numbers may contain only digits, parentheses, hyphens, and spaces.",
                nameof(phone));
        }

        var digits = new string(phone.Where(char.IsAsciiDigit).ToArray());
        if (digits.Length is not (10 or 11))
        {
            throw new ArgumentException(
                "A phone number must contain 10 or 11 digits, including its area code.",
                nameof(phone));
        }

        return new ContactPhone
        {
            Id = Guid.NewGuid(),
            ContactId = contactId,
            UserId = userId,
            Digits = digits,
            IsActive = true
        };
    }
}
