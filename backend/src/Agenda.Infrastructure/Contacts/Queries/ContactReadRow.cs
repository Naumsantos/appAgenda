namespace Agenda.Infrastructure.Contacts.Queries;

internal sealed record ContactReadRow(
    Guid Id,
    string Name,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc)
{
    // Npgsql exposes PostgreSQL timestamptz values as UTC DateTime instances.
    public DateTimeOffset CreatedAtUtcOffset =>
        new(DateTime.SpecifyKind(CreatedAtUtc, DateTimeKind.Utc));

    public DateTimeOffset UpdatedAtUtcOffset =>
        new(DateTime.SpecifyKind(UpdatedAtUtc, DateTimeKind.Utc));
}
