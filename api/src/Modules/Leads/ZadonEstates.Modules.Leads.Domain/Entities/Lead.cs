using ZadonEstates.Shared.Domain.Entities;

namespace ZadonEstates.Modules.Leads.Domain.Entities;

public class Lead : BaseCityEntity
{
    public Guid ListingId { get; private set; }
    public Guid BuyerId { get; private set; }
    public Guid SellerId { get; private set; }
    public LeadStatus Status { get; private set; } = LeadStatus.New;

    private Lead() { }
}

public enum LeadStatus
{
    New,
    Contacted,
    VisitScheduled,
    Visited,
    Negotiation,
    Won,
    Lost
}
