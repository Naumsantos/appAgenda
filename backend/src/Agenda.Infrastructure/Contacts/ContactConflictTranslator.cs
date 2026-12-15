using Agenda.Application.Common;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Agenda.Infrastructure.Contacts;

internal static class ContactConflictTranslator
{
    public static ConflictException? Translate(DbUpdateException exception)
    {
        if (exception.InnerException is not PostgresException
            {
                SqlState: PostgresErrorCodes.UniqueViolation,
                ConstraintName: { } constraintName
            })
        {
            return null;
        }

        return constraintName switch
        {
            "IX_Contacts_UserId_NameKey_Active" => new ConflictException(
                "A contact with this name already exists.",
                "name"),
            "IX_ContactEmails_UserId_NormalizedEmail_Active" => new ConflictException(
                "An email already belongs to an active contact.",
                "emails"),
            "IX_ContactPhones_UserId_Digits_Active" => new ConflictException(
                "A phone already belongs to an active contact.",
                "phones"),
            _ => null
        };
    }
}
