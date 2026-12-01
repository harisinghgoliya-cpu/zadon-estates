namespace ZadonEstates.Shared.Application.Outbox;

public interface IOutboxWriter
{
    // Stages an outbox message — caller commits in same transaction
    void Stage(string eventType, object payload);
}
