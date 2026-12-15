using Agenda.Application.Common;
using Agenda.Application.Contacts;
using Agenda.Domain.Contacts;
using Agenda.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Agenda.Infrastructure.Contacts;

public sealed class ContactUpdateRepository(AgendaDbContext dbContext)
    : IContactUpdateRepository
{
    public async Task<Contact> UpdateAsync(
        Guid userId,
        Guid contactId,
        string name,
        IReadOnlyList<string> emails,
        IReadOnlyList<string> phones,
        DateTimeOffset updatedAtUtc,
        CancellationToken cancellationToken)
    {
        await using var transaction =
            await dbContext.Database.BeginTransactionAsync(cancellationToken);
        var contact = await dbContext.Contacts.SingleOrDefaultAsync(
            existing =>
                existing.Id == contactId &&
                existing.UserId == userId &&
                existing.DeletedAtUtc == null &&
                existing.MergedIntoContactId == null,
            cancellationToken)
            ?? throw new NotFoundException("Contact not found.");

        contact.ReplaceDetails(name, emails, phones, updatedAtUtc);

        if (await dbContext.Contacts.AnyAsync(
                existing =>
                    existing.Id != contactId &&
                    existing.UserId == userId &&
                    existing.NameKey == contact.NameKey &&
                    existing.DeletedAtUtc == null &&
                    existing.MergedIntoContactId == null,
                cancellationToken))
        {
            throw new ConflictException("A contact with this name already exists.", "name");
        }

        var emailValues = contact.Emails
            .Select(email => email.NormalizedEmail)
            .ToArray();
        if (await dbContext.ContactEmails.AnyAsync(
                existing =>
                    existing.ContactId != contactId &&
                    existing.UserId == userId &&
                    existing.IsActive &&
                    emailValues.Contains(existing.NormalizedEmail),
                cancellationToken))
        {
            throw new ConflictException(
                "An email already belongs to an active contact.",
                "emails");
        }

        var phoneValues = contact.Phones
            .Select(phone => phone.Digits)
            .ToArray();
        if (await dbContext.ContactPhones.AnyAsync(
                existing =>
                    existing.ContactId != contactId &&
                    existing.UserId == userId &&
                    existing.IsActive &&
                    phoneValues.Contains(existing.Digits),
                cancellationToken))
        {
            throw new ConflictException(
                "A phone already belongs to an active contact.",
                "phones");
        }

        await dbContext.ContactEmails
            .Where(email =>
                email.ContactId == contactId &&
                email.UserId == userId &&
                email.IsActive)
            .ExecuteDeleteAsync(cancellationToken);
        await dbContext.ContactPhones
            .Where(phone =>
                phone.ContactId == contactId &&
                phone.UserId == userId &&
                phone.IsActive)
            .ExecuteDeleteAsync(cancellationToken);

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return contact;
        }
        catch (DbUpdateException exception)
        {
            var conflict = ContactConflictTranslator.Translate(exception);
            if (conflict is null)
            {
                throw;
            }

            throw conflict;
        }
    }
}
