using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Admin.Application.Queries.GetPendingListings;

/// <summary>
/// Returns listings with status PendingReview via raw SQL cross-schema read.
/// ADM-R01, ADM-R03. Admin only endpoint.
/// GEN-API-05: cursor-based pagination, default 20.
/// </summary>
public sealed record GetPendingListingsQuery(Guid? Cursor, int PageSize = 20)
    : IQuery<CursorPage<PendingListingDto>>;

public sealed record PendingListingDto(
    Guid Id,
    string Title,
    string Type,
    long PriceInPaise,
    DateTimeOffset SubmittedAt);
