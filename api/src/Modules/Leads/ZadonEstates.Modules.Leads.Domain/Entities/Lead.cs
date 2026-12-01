using ZadonEstates.Shared.Domain.Entities;
using ZadonEstates.Shared.Domain.Exceptions;

namespace ZadonEstates.Modules.Leads.Domain.Entities;

// GEN-STATE-01: state machine — transitions are domain methods only
// LDS-R04: New → Contacted → Qualified → Closed | any → Expired
public sealed class Lead : BaseEntity
{
    public Guid ListingId { get; private set; }
    public Guid BuyerId { get; private set; }     // who enquired
    public Guid OwnerId { get; private set; }      // listing owner at time of lead
    public Guid? AgentId { get; private set; }     // assigned agent if any
    public Guid CityId { get; private set; }
    public LeadStatus Status { get; private set; } = LeadStatus.New;
    public string? BuyerMessage { get; private set; }  // initial message, max 500 chars
    public string? SellerNote { get; private set; }     // seller's internal note
    public DateTimeOffset ExpiresAt { get; private set; }
    public DateTimeOffset? ContactedAt { get; private set; }
    public DateTimeOffset? QualifiedAt { get; private set; }
    public DateTimeOffset? ClosedAt { get; private set; }

    private Lead() { }  // EF

    public static Lead Create(Guid listingId, Guid buyerId, Guid ownerId, Guid? agentId,
        Guid cityId, string? message, DateTimeOffset now, int expiryDays)
    {
        // LDS-R03 enforcement is in the handler (check for existing active lead)
        return new Lead
        {
            Id = Guid.CreateVersion7(),
            ListingId = listingId,
            BuyerId = buyerId,
            OwnerId = ownerId,
            AgentId = agentId,
            CityId = cityId,
            BuyerMessage = message,
            ExpiresAt = now.AddDays(expiryDays),
            CreatedAt = now,
            UpdatedAt = now,
            Status = LeadStatus.New
        };
    }

    // LDS-R05: status updates — owner/agent only (enforced in handler)

    /// <summary>New → Contacted (LDS-R04).</summary>
    public void MarkContacted(string? note, DateTimeOffset now)
    {
        EnsureStatus(LeadStatus.New, nameof(MarkContacted));
        Status = LeadStatus.Contacted;
        SellerNote = note;
        ContactedAt = now;
        UpdatedAt = now;
    }

    /// <summary>Contacted → Qualified (LDS-R04).</summary>
    public void Qualify(string? note, DateTimeOffset now)
    {
        EnsureStatus(LeadStatus.Contacted, nameof(Qualify));
        Status = LeadStatus.Qualified;
        SellerNote = note;
        QualifiedAt = now;
        UpdatedAt = now;
    }

    /// <summary>New|Contacted|Qualified → Closed (LDS-R04).</summary>
    public void Close(string? note, DateTimeOffset now)
    {
        if (Status is not (LeadStatus.New or LeadStatus.Contacted or LeadStatus.Qualified))
        {
            throw new DomainValidationException("LDS_INVALID_STATE_TRANSITION",
                $"Cannot Close from {Status}.");
        }
        Status = LeadStatus.Closed;
        SellerNote = note;
        ClosedAt = now;
        UpdatedAt = now;
    }

    /// <summary>Any non-Closed → Expired (LDS-R04).</summary>
    public void Expire(DateTimeOffset now)
    {
        // No-op if already Closed (guard against worker re-processing)
        if (Status == LeadStatus.Closed)
        {
            return;
        }
        Status = LeadStatus.Expired;
        UpdatedAt = now;
    }

    private void EnsureStatus(LeadStatus required, string op)
    {
        if (Status != required)
        {
            throw new DomainValidationException("LDS_INVALID_STATE_TRANSITION",
                $"Cannot {op} from {Status}. Required status: {required}.");
        }
    }
}

// LDS-R04
public enum LeadStatus { New, Contacted, Qualified, Closed, Expired }
