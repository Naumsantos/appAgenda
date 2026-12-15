using Agenda.Infrastructure.Identity;
using Agenda.Domain.Contacts;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Agenda.Infrastructure.Persistence;

public sealed class AgendaDbContext(
    DbContextOptions<AgendaDbContext> options)
    : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>(options)
{
    public DbSet<Contact> Contacts => Set<Contact>();
    public DbSet<ContactEmail> ContactEmails => Set<ContactEmail>();
    public DbSet<ContactPhone> ContactPhones => Set<ContactPhone>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(user => user.Email)
                .HasMaxLength(256)
                .IsRequired();
            entity.Property(user => user.NormalizedEmail)
                .HasMaxLength(256)
                .IsRequired();
            entity.Property(user => user.CreatedAtUtc).IsRequired();
            entity.HasIndex(user => user.NormalizedEmail)
                .HasDatabaseName("EmailIndex")
                .IsUnique();
        });

        builder.ApplyConfigurationsFromAssembly(typeof(AgendaDbContext).Assembly);
    }
}
