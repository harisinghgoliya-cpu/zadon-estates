using ZadonEstates.Shared.Domain.Entities;

namespace ZadonEstates.Modules.Payments.Domain.Entities;

public class Order : BaseCityEntity
{
    public Guid BuyerId { get; private set; }
    /// <summary>Amount in paise.</summary>
    public long AmountPaise { get; private set; }
    public OrderStatus Status { get; private set; } = OrderStatus.Created;

    private Order() { }
}

public enum OrderStatus
{
    Created,
    Pending,
    Paid,
    Failed,
    Expired,
    Fulfilled,
    RefundPending,
    Refunded,
    PartiallyRefunded
}
