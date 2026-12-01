using ZadonEstates.Modules.Leads.Application.DTOs;
using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Leads.Application.Queries.GetMyLeads;

/// <summary>
/// Returns the authenticated buyer's own leads.
/// LDS-R09: Cursor-based pagination default 20 max 50.
/// </summary>
public sealed record GetMyLeadsQuery(
    Guid BuyerId,
    Guid? Cursor,
    int PageSize = 20) : IQuery<CursorPage<LeadDto>>;
