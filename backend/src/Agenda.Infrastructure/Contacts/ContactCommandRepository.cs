using Agenda.Application.Common;
using Agenda.Application.Contacts;
using Agenda.Domain.Contacts;
using Agenda.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Agenda.Infrastructure.Contacts;

public sealed class ContactCommandRepository(AgendaDbContext dbContext)
    : IContactCommandRepository
{
    public async Task<Contact> CreateAsync(
        Contact contact,
        CancellationToken cancellationToken)
    {
        await using var transaction =
            await dbContext.Database.BeginTransactionAsync(cancellationToken);

        if (await dbContext.Contacts.AnyAsync(
                existing =>
                    existing.UserId == contact.UserId &&
                    existing.NameKey == contact.NameKey &&
                    existing.DeletedAtUtc == null &&
                    existing.MergedIntoContactId == null,
                cancellationToken))
        {
            throw new ConflictException("A contact with this name already exists.", "name");
        }

        var emails = contact.Emails.Select(email => email.NormalizedEmail).ToArray();
        if (await dbContext.ContactEmails.AnyAsync(
                existing =>
                    existing.UserId == contact.UserId &&
                    existing.IsActive &&
                    emails.Contains(existing.NormalizedEmail),
                cancellationToken))
        {
            throw new ConflictException(
                "An email already belongs to an active contact.",
                "emails");
        }

        var phones = contact.Phones.Select(phone => phone.Digits).ToArray();
        if (await dbContext.ContactPhones.AnyAsync(
                existing =>
                    existing.UserId == contact.UserId &&
                    existing.IsActive &&
                    phones.Contains(existing.Digits),
                cancellationToken))
        {
            throw new ConflictException(
                "A phone already belongs to an active contact.",
                "phones");
        }

        dbContext.Contacts.Add(contact);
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
