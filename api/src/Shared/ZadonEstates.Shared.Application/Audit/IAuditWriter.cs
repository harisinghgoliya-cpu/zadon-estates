namespace ZadonEstates.Shared.Application.Audit;

// AUD-01: Every data change must be audited
// AUD-02: Append-only — never update or delete audit rows
public interface IAuditWriter
{
    // Write in same DB transaction as the change (AUD-01)
    Task WriteAsync(AuditEvent evt, CancellationToken ct = default);
}

public sealed record AuditEvent(
    string EventName,          // from rulebook 4.3 (e.g. "USER_REGISTERED", "USER_SIGNED_IN")
    string Module,             // e.g. "Identity"
    Guid EntityId,             // ID of the changed entity
    string EntityType,         // e.g. "User"
    Guid? ActorId,             // who caused it (null for anonymous/system)
    Guid? CityId,
    string? Reason,            // required for admin actions
    IReadOnlyDictionary<string, ChangedField>? ChangedFields = null,
    string? IpAddress = null
);

// AUD-04: Store only changed fields as {field: {from, to}}, sensitive values masked
public sealed record ChangedField(string? From, string? To);
