using Agenda.Domain.Contacts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Agenda.Infrastructure.Persistence.Configurations;

public sealed class ContactEmailConfiguration : IEntityTypeConfiguration<ContactEmail>
{
    public void Configure(EntityTypeBuilder<ContactEmail> builder)
    {
        builder.ToTable("ContactEmails");
        builder.HasKey(email => email.Id);
        builder.Property(email => email.Id).ValueGeneratedNever();
        builder.Property(email => email.UserId).IsRequired();
        builder.Property(email => email.ContactId).IsRequired();
        builder.Property(email => email.NormalizedEmail)
            .HasMaxLength(256)
            .IsRequired();
        builder.Property(email => email.IsActive).IsRequired();
        builder.HasIndex(email => new { email.UserId, email.NormalizedEmail })
            .IsUnique()
            .HasFilter("\"IsActive\" = TRUE")
            .HasDatabaseName("IX_ContactEmails_UserId_NormalizedEmail_Active");
        builder.HasOne<Contact>()
            .WithMany(contact => contact.Emails)
            .HasForeignKey(email => new { email.ContactId, email.UserId })
            .HasPrincipalKey(contact => new { contact.Id, contact.UserId })
            .OnDelete(DeleteBehavior.Cascade);
    }
}
