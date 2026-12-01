using ZadonEstates.Shared.Domain.Entities;

namespace ZadonEstates.Modules.Notifications.Domain.Entities;

public class Notification : BaseEntity
{
    public Guid RecipientId { get; private set; }
    public string Channel { get; private set; } = default!;
    public string TemplateKey { get; private set; } = default!;
    public NotificationStatus Status { get; private set; } = NotificationStatus.Queued;

    private Notification() { }
}

public enum NotificationStatus { Queued, Sent, Delivered, Failed, Read }
