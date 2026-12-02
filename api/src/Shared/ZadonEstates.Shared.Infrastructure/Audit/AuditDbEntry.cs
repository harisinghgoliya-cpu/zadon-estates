namespace ZadonEstates.Shared.Infrastructure.Audit;

// Maps to audit.audit_events table (created in init.sql)
// AUD-02: INSERT only — no update or delete
public sealed class AuditDbEntry
{
    public Guid Id { get; init; } = Guid.CreateVersion7();
    public string EventName { get; init; } = default!;
    public string Module { get; init; } = default!;
    public Guid EntityId { get; init; }
    public string EntityType { get; init; } = default!;
    public Guid? ActorId { get; init; }
    public Guid? CityId { get; init; }
    public string? Reason { get; init; }
    public string? ChangedFields { get; init; }  // JSON
    public string? IpAddress { get; init; }
    public string? PreviousHash { get; init; }   // AUD-05: hash chain
    public string Hash { get; init; } = default!; // SHA-256 of (EventName+EntityId+CreatedAt+PreviousHash)
    public DateTimeOffset CreatedAt { get; init; }
}
