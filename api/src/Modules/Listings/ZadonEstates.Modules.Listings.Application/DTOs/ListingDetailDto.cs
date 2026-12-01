using ZadonEstates.Modules.Listings.Domain.Entities;

namespace ZadonEstates.Modules.Listings.Application.DTOs;

/// <summary>Full listing detail including signed photo URLs (5 min expiry; GEN-SEC-04).</summary>
public sealed record ListingDetailDto(
    Guid Id,
    Guid OwnerId,
    Guid CityId,
    Guid LocalityId,
    Guid? LandmarkId,
    ListingType Type,
    ListingStatus Status,
    string Title,
    string Description,
    long PriceInPaise,
    decimal AreaInSqMetres,
    decimal OriginalAreaValue,
    AreaUnit OriginalAreaUnit,
    string? AddressLine,
    string? ReraNumber,
    int PhotoCount,
    IReadOnlyList<PhotoDto> Photos,
    DateTimeOffset? SubmittedAt,
    DateTimeOffset? ApprovedAt,
    DateTimeOffset? RejectedAt,
    string? RejectionReason,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt
);

public sealed record PhotoDto(
    Guid Id,
    string SignedUrl,   // 5-minute signed URL — never store this, regenerate on each request
    int SortOrder,
    bool IsPrimary
);
