namespace ZadonEstates.Modules.Leads.Application.Abstractions;

// GEN-ARC-05: Modules must not access each other's tables directly.
// Cross-schema read is permitted here as a read-only denormalized query in the same DB
// (Leads.Infrastructure implements this via raw SQL against listings.listings).
// A proper integration-event approach will replace this once an event-sourced read model is available.
public interface IListingsReadFacade
{
    Task<ListingInfo?> GetListingForLeadAsync(Guid listingId, CancellationToken ct = default);
}

/// <summary>
/// Minimal listing projection needed to validate lead creation.
/// LDS-R08: does not expose seller phone or email.
/// </summary>
public sealed record ListingInfo(
    Guid Id,
    Guid OwnerId,
    Guid? AgentId,
    Guid CityId,
    string Title,
    string Status   // "Active" etc.
);
