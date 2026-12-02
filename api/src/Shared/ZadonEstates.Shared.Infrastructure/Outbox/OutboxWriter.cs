using System.Text.Json;
using ZadonEstates.Shared.Application.Outbox;

namespace ZadonEstates.Shared.Infrastructure.Outbox;

/// <summary>
/// Stages outbox messages via EF tracker — caller commits in same transaction.
/// GEN-ARC-07: side effects go through outbox, not synchronous calls.
/// </summary>
internal sealed class OutboxWriter(OutboxDbContext outboxDb, TimeProvider time) : IOutboxWriter
{
    public void Stage(string eventType, object payload)
    {
        var message = new OutboxMessage
        {
            EventType = eventType,
            Payload = JsonSerializer.Serialize(payload),
            CreatedAt = time.GetUtcNow(),
        };

        outboxDb.OutboxMessages.Add(message);
        // Caller (UoW) commits; audit + data + outbox all in one transaction.
    }
}
