using FluentAssertions;
using ZadonEstates.Modules.Leads.Domain.Entities;
using ZadonEstates.Shared.Domain.Exceptions;

namespace ZadonEstates.UnitTests.Modules.Leads;

/// <summary>
/// Domain state machine tests for Lead entity.
/// GEN-STATE-01: transitions in domain methods; unlisted transitions throw.
/// LDS-R04: New → Contacted → Qualified → Closed | any → Expired.
/// </summary>
public class LeadEntityTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 1, 10, 0, 0, TimeSpan.Zero);
    private static readonly Guid ListingId = Guid.NewGuid();
    private static readonly Guid BuyerId = Guid.NewGuid();
    private static readonly Guid OwnerId = Guid.NewGuid();

    private static Lead CreateNewLead()
    {
        return Lead.Create(ListingId, BuyerId, OwnerId, agentId: null, cityId: Guid.NewGuid(),
            message: "Interested in this property", now: Now, expiryDays: 30);
    }

    // ===== LDS-R04: Allowed transitions =====

    // LDS-R04: Create → Status is New
    [Fact]
    public void LDS_R04_Create_SetsStatusNew()
    {
        var lead = CreateNewLead();
        lead.Status.Should().Be(LeadStatus.New);
        lead.ExpiresAt.Should().Be(Now.AddDays(30));
        lead.BuyerMessage.Should().Be("Interested in this property");
    }

    // LDS-R04: New → Contacted
    [Fact]
    public void LDS_R04_MarkContacted_TransitionsFromNew()
    {
        var lead = CreateNewLead();
        lead.MarkContacted("Called buyer", Now);
        lead.Status.Should().Be(LeadStatus.Contacted);
        lead.ContactedAt.Should().Be(Now);
        lead.SellerNote.Should().Be("Called buyer");
        lead.UpdatedAt.Should().Be(Now);
    }

    // LDS-R04: Contacted → Qualified
    [Fact]
    public void LDS_R04_Qualify_TransitionsFromContacted()
    {
        var lead = CreateNewLead();
        lead.MarkContacted(null, Now);
        lead.Qualify("Budget confirmed", Now);
        lead.Status.Should().Be(LeadStatus.Qualified);
        lead.QualifiedAt.Should().Be(Now);
        lead.SellerNote.Should().Be("Budget confirmed");
    }

    // LDS-R04: Close from Qualified
    [Fact]
    public void LDS_R04_Close_TransitionsFromQualifiedOrContactedOrNew()
    {
        // Close from New
        var lead1 = CreateNewLead();
        lead1.Close("Deal done", Now);
        lead1.Status.Should().Be(LeadStatus.Closed);
        lead1.ClosedAt.Should().Be(Now);

        // Close from Contacted
        var lead2 = CreateNewLead();
        lead2.MarkContacted(null, Now);
        lead2.Close("Not interested", Now);
        lead2.Status.Should().Be(LeadStatus.Closed);

        // Close from Qualified
        var lead3 = CreateNewLead();
        lead3.MarkContacted(null, Now);
        lead3.Qualify(null, Now);
        lead3.Close("Sold", Now);
        lead3.Status.Should().Be(LeadStatus.Closed);
    }

    // ===== LDS-R04: Disallowed transitions =====

    // LDS-R04: MarkContacted from Qualified throws
    [Fact]
    public void LDS_R04_MarkContacted_ThrowsFromQualified()
    {
        var lead = CreateNewLead();
        lead.MarkContacted(null, Now);
        lead.Qualify(null, Now);

        var act = () => lead.MarkContacted("Re-contact", Now);
        act.Should().Throw<DomainValidationException>()
            .Which.Code.Should().Be("LDS_INVALID_STATE_TRANSITION");
    }

    // LDS-R04: MarkContacted from Closed throws
    [Fact]
    public void LDS_R04_MarkContacted_ThrowsFromClosed()
    {
        var lead = CreateNewLead();
        lead.Close(null, Now);

        var act = () => lead.MarkContacted("Try again", Now);
        act.Should().Throw<DomainValidationException>()
            .Which.Code.Should().Be("LDS_INVALID_STATE_TRANSITION");
    }

    // LDS-R04: Expire from non-Closed → sets Expired
    [Fact]
    public void LDS_R04_Expire_SetsExpiredForNonClosed()
    {
        var lead = CreateNewLead();
        lead.Expire(Now);
        lead.Status.Should().Be(LeadStatus.Expired);
        lead.UpdatedAt.Should().Be(Now);
    }

    // LDS-R04: Expire from Closed → no-op (guard)
    [Fact]
    public void LDS_R04_Expire_NoOpForClosed()
    {
        var lead = CreateNewLead();
        lead.Close(null, Now);
        lead.Expire(Now);
        lead.Status.Should().Be(LeadStatus.Closed); // must remain Closed
    }

    // LDS-R04: Close from Expired → throws
    [Fact]
    public void LDS_R04_Close_ThrowsFromExpired()
    {
        var lead = CreateNewLead();
        lead.Expire(Now);

        var act = () => lead.Close(null, Now);
        act.Should().Throw<DomainValidationException>()
            .Which.Code.Should().Be("LDS_INVALID_STATE_TRANSITION");
    }

    // LDS-R04: Qualify from New (must be Contacted first) → throws
    [Fact]
    public void LDS_R04_Qualify_ThrowsFromNew()
    {
        var lead = CreateNewLead();

        var act = () => lead.Qualify(null, Now);
        act.Should().Throw<DomainValidationException>()
            .Which.Code.Should().Be("LDS_INVALID_STATE_TRANSITION");
    }
}
