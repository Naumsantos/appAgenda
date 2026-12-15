using Agenda.Domain.Contacts;
using Agenda.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Agenda.Infrastructure.Persistence.Configurations;

public sealed class ContactConfiguration : IEntityTypeConfiguration<Contact>
{
    public void Configure(EntityTypeBuilder<Contact> builder)
    {
        builder.ToTable("Contacts");
        builder.HasKey(contact => contact.Id);
        builder.Property(contact => contact.Id).ValueGeneratedNever();
        builder.Property(contact => contact.UserId).IsRequired();
        builder.Property(contact => contact.Name)
            .HasMaxLength(100)
            .IsRequired();
        builder.Property(contact => contact.NameKey)
            .HasMaxLength(200)
            .UseCollation("C")
            .IsRequired();
        builder.Property(contact => contact.CreatedAtUtc).IsRequired();
        builder.Property(contact => contact.UpdatedAtUtc).IsRequired();
        builder.HasAlternateKey(contact => new { contact.Id, contact.UserId })
            .HasName("AK_Contacts_Id_UserId");
        builder.HasIndex(contact => new { contact.UserId, contact.NameKey })
            .IsUnique()
            .HasFilter("\"DeletedAtUtc\" IS NULL AND \"MergedIntoContactId\" IS NULL")
            .HasDatabaseName("IX_Contacts_UserId_NameKey_Active");
        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(contact => contact.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<Contact>()
            .WithMany()
            .HasForeignKey(contact => new { contact.MergedIntoContactId, contact.UserId })
            .HasPrincipalKey(contact => new { contact.Id, contact.UserId })
            .OnDelete(DeleteBehavior.Restrict);
        builder.Navigation(contact => contact.Emails)
            .HasField("_emails")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(contact => contact.Phones)
            .HasField("_phones")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
