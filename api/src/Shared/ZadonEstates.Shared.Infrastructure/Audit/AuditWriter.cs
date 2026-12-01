using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using ZadonEstates.Shared.Application.Audit;

namespace ZadonEstates.Shared.Infrastructure.Audit;

// AUD-05: Hash-chained. AUD-06: Written in same transaction.
internal sealed class AuditWriter(AuditDbContext auditDb, TimeProvider time) : IAuditWriter
{
    public async Task WriteAsync(AuditEvent evt, CancellationToken ct)
    {
        var now = time.GetUtcNow();

        // AUD-05: get last hash for chain
        var previousHash = await auditDb.AuditEvents
            .OrderByDescending(e => e.CreatedAt)
            .Select(e => e.Hash)
            .FirstOrDefaultAsync(ct);

        var changedFieldsJson = evt.ChangedFields is not null
            ? JsonSerializer.Serialize(evt.ChangedFields)
            : null;

        // AUD-05: Hash = SHA-256(EventName + EntityId + CreatedAt + PreviousHash)
        var hashInput = $"{evt.EventName}|{evt.EntityId}|{now:O}|{previousHash ?? "GENESIS"}";
        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(hashInput))).ToLowerInvariant();

        var entry = new AuditDbEntry
        {
            EventName = evt.EventName,
            Module = evt.Module,
            EntityId = evt.EntityId,
            EntityType = evt.EntityType,
            ActorId = evt.ActorId,
            CityId = evt.CityId,
            Reason = evt.Reason,
            ChangedFields = changedFieldsJson,
            IpAddress = evt.IpAddress,
            PreviousHash = previousHash,
            Hash = hash,
            CreatedAt = now,
        };

        auditDb.AuditEvents.Add(entry);
        // NOTE: caller must call SaveChanges — AuditWriter only stages the row.
        // This guarantees same-transaction write (AUD-06): caller's UoW SaveChanges commits both.
    }
}
