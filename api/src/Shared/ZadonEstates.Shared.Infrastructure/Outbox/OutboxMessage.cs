namespace ZadonEstates.Shared.Infrastructure.Outbox;

public sealed class OutboxMessage
{
    public Guid Id { get; init; } = Guid.CreateVersion7();
    public string EventType { get; init; } = default!;   // e.g. "listing.activated"
    public string Payload { get; init; } = default!;      // JSON
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset? ProcessedAt { get; set; }
    public string? Error { get; set; }
    public int RetryCount { get; set; }
}
