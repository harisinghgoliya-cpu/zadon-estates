using ZadonEstates.Modules.Listings.Application.Abstractions;
using ZadonEstates.Modules.Listings.Application.DTOs;
using ZadonEstates.Modules.Listings.Domain.Entities;
using ZadonEstates.Shared.Application.CQRS;
using ZadonEstates.Shared.Application.Exceptions;

namespace ZadonEstates.Modules.Listings.Application.Queries.GetListingById;

/// <summary>
/// Handler for the dedicated listing-detail endpoint.
/// Rules: GEN-API-09 (hide non-active from public), GEN-SEC-04 (5-min signed URLs).
/// </summary>
internal sealed class GetListingByIdQueryHandler(
    IListingRepository listingRepo,
    IPhotoRepository photoRepo,
    IPhotoStorageService photoStorage)
    : IQueryHandler<GetListingByIdQuery, ListingDetailDto>
{
    public async Task<ListingDetailDto> Handle(GetListingByIdQuery request, CancellationToken ct)
    {
        var listing = await listingRepo.FindByIdAsync(request.ListingId, ct)
            ?? throw new NotFoundException($"Listing {request.ListingId} not found.");

        // Deleted listings never shown (even to owner) via this endpoint
        if (listing.Status == ListingStatus.Deleted)
        {
            throw new NotFoundException($"Listing {request.ListingId} not found.");
        }

        // GEN-API-09: non-active listings hidden from public (return 404, not 403)
        bool isOwner = request.ActorId.HasValue && request.ActorId == listing.OwnerId;
        if (listing.Status != ListingStatus.Active && !isOwner)
        {
            throw new NotFoundException($"Listing {request.ListingId} not found.");
        }

        var photos = await photoRepo.GetByListingAsync(listing.Id, ct);

        // Generate 5-minute signed URLs (GEN-SEC-04)
        var photoDtos = new List<PhotoDto>(photos.Count);
        foreach (var photo in photos.OrderBy(p => p.SortOrder))
        {
            var signedUrl = await photoStorage.GetSignedUrlAsync(photo.BlobPath, ct);
            photoDtos.Add(new PhotoDto(photo.Id, signedUrl, photo.SortOrder, photo.IsPrimary));
        }

        return new ListingDetailDto(
            Id: listing.Id,
            OwnerId: listing.OwnerId,
            CityId: listing.CityId,
            LocalityId: listing.LocalityId,
            LandmarkId: listing.LandmarkId,
            Type: listing.Type,
            Status: listing.Status,
            Title: listing.Title,
            Description: listing.Description,
            PriceInPaise: listing.PriceInPaise,
            AreaInSqMetres: listing.AreaInSqMetres,
            OriginalAreaValue: listing.OriginalAreaValue,
            OriginalAreaUnit: listing.OriginalAreaUnit,
            AddressLine: isOwner ? listing.AddressLine : null,
            ReraNumber: isOwner ? listing.ReraNumber : null,
            PhotoCount: listing.PhotoCount,
            Photos: photoDtos,
            SubmittedAt: listing.SubmittedAt,
            ApprovedAt: listing.ApprovedAt,
            RejectedAt: listing.RejectedAt,
            RejectionReason: isOwner ? listing.RejectionReason : null,
            CreatedAt: listing.CreatedAt,
            UpdatedAt: listing.UpdatedAt);
    }
}
