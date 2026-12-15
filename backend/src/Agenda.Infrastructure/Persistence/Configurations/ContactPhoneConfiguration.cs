using Agenda.Domain.Contacts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Agenda.Infrastructure.Persistence.Configurations;

public sealed class ContactPhoneConfiguration : IEntityTypeConfiguration<ContactPhone>
{
    public void Configure(EntityTypeBuilder<ContactPhone> builder)
    {
        builder.ToTable("ContactPhones");
        builder.HasKey(phone => phone.Id);
        builder.Property(phone => phone.Id).ValueGeneratedNever();
        builder.Property(phone => phone.UserId).IsRequired();
        builder.Property(phone => phone.ContactId).IsRequired();
        builder.Property(phone => phone.Digits)
            .HasMaxLength(11)
            .IsRequired();
        builder.Property(phone => phone.IsActive).IsRequired();
        builder.HasIndex(phone => new { phone.UserId, phone.Digits })
            .IsUnique()
            .HasFilter("\"IsActive\" = TRUE")
            .HasDatabaseName("IX_ContactPhones_UserId_Digits_Active");
        builder.HasOne<Contact>()
            .WithMany(contact => contact.Phones)
            .HasForeignKey(phone => new { phone.ContactId, phone.UserId })
            .HasPrincipalKey(contact => new { contact.Id, contact.UserId })
            .OnDelete(DeleteBehavior.Cascade);
    }
}
