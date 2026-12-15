using System.Text.RegularExpressions;

namespace Agenda.Application.Contacts;

internal static partial class ContactWriteRules
{
    [GeneratedRegex(@"^[^@\s]+@[^@\s]+$", RegexOptions.CultureInvariant)]
    private static partial Regex EmailPattern();

    public static bool IsValidName(string? name) =>
        !string.IsNullOrWhiteSpace(name) && name.Trim().Length is >= 3 and <= 100;

    public static bool IsValidEmail(string? email) =>
        !string.IsNullOrWhiteSpace(email)
        && email.Trim().Length <= 256
        && EmailPattern().IsMatch(email.Trim());

    public static bool IsValidPhone(string? phone)
    {
        if (string.IsNullOrWhiteSpace(phone))
        {
            return false;
        }

        var digits = 0;
        foreach (var character in phone)
        {
            if (char.IsAsciiDigit(character))
            {
                digits++;
            }
            else if (character is not ('(' or ')' or '-' or ' '))
            {
                return false;
            }
        }

        return digits is 10 or 11;
    }
}
