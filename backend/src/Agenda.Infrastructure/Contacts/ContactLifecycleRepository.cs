using Agenda.Application.Common;
using Agenda.Application.Contacts;
using Agenda.Domain.Contacts;
using Agenda.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Agenda.Infrastructure.Contacts;

public sealed class ContactLifecycleRepository(AgendaDbContext dbContext)
    : IContactLifecycleRepository
{
    public async Task DeleteAsync(
        Guid userId,
        Guid contactId,
        DateTimeOffset deletedAtUtc,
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

        contact.SoftDelete(deletedAtUtc);
        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    public async Task<Contact> RestoreAsync(
        Guid userId,
        Guid contactId,
        DateTimeOffset restoredAtUtc,
        CancellationToken cancellationToken)
    {
        await using var transaction =
            await dbContext.Database.BeginTransactionAsync(cancellationToken);
        var source = await dbContext.Contacts
            .Include(contact => contact.Emails)
            .Include(contact => contact.Phones)
            .SingleOrDefaultAsync(
                existing =>
                    existing.Id == contactId &&
                    existing.UserId == userId &&
                    existing.DeletedAtUtc != null &&
                    existing.MergedIntoContactId == null,
                cancellationToken)
            ?? throw new NotFoundException("Contact not found.");

        var target = await dbContext.Contacts
            .Include(contact => contact.Emails)
            .Include(contact => contact.Phones)
            .SingleOrDefaultAsync(
                existing =>
                    existing.UserId == userId &&
                    existing.NameKey == source.NameKey &&
                    existing.DeletedAtUtc == null &&
                    existing.MergedIntoContactId == null,
                cancellationToken);

        var emailValues = source.Emails
            .Select(email => email.NormalizedEmail)
            .ToArray();
        var phoneValues = source.Phones
            .Select(phone => phone.Digits)
            .ToArray();
        var assignedEmails = await dbContext.ContactEmails
            .Where(email =>
                email.UserId == userId &&
                email.IsActive &&
                emailValues.Contains(email.NormalizedEmail))
            .Select(email => email.NormalizedEmail)
            .ToArrayAsync(cancellationToken);
        var assignedPhones = await dbContext.ContactPhones
            .Where(phone =>
                phone.UserId == userId &&
                phone.IsActive &&
                phoneValues.Contains(phone.Digits))
            .Select(phone => phone.Digits)
            .ToArrayAsync(cancellationToken);
        var availableEmails = emailValues
            .Except(assignedEmails, StringComparer.Ordinal)
            .ToHashSet(StringComparer.Ordinal);
        var availablePhones = phoneValues
            .Except(assignedPhones, StringComparer.Ordinal)
            .ToHashSet(StringComparer.Ordinal);

        if (target is null)
        {
            try
            {
                source.Restore(restoredAtUtc, availableEmails, availablePhones);
            }
            catch (InvalidOperationException)
            {
                throw new ConflictException(
                    "No email or phone remains available to restore this contact.",
                    "contact");
            }
        }
        else
        {
            source.MergeInto(target, availableEmails, availablePhones, restoredAtUtc);
        }

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return target ?? source;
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
