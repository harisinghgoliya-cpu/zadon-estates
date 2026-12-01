using ZadonEstates.Modules.Leads.Application.DTOs;
using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Leads.Application.Queries.GetListingLeads;

/// <summary>
/// Returns all leads for a given listing — seller/agent view.
/// LDS-R05: ActorId is checked in the handler (must be owner or agent).
/// LDS-R09: Cursor-based pagination default 20 max 50.
/// </summary>
public sealed record GetListingLeadsQuery(
    Guid ListingId,
    Guid ActorId,
    Guid? Cursor,
    int PageSize = 20) : IQuery<CursorPage<LeadDto>>;
