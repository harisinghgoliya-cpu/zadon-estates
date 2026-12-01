using ZadonEstates.Modules.Listings.Application.Abstractions;
using ZadonEstates.Modules.Listings.Application.DTOs;
using ZadonEstates.Modules.Listings.Domain.Entities;
using ZadonEstates.Shared.Application.CQRS;
using ZadonEstates.Shared.Application.Exceptions;

namespace ZadonEstates.Modules.Listings.Application.Queries.GetListing;

internal sealed class GetListingQueryHandler(
    IListingRepository listingRepo,
    IPhotoRepository photoRepo,
    IPhotoStorageService photoStorage)
    : IQueryHandler<GetListingQuery, ListingDetailDto>
{
    public async Task<ListingDetailDto> Handle(GetListingQuery request, CancellationToken ct)
    {
        var listing = await listingRepo.FindByIdAsync(request.ListingId, ct)
            ?? throw new NotFoundException($"Listing {request.ListingId} not found.");

        // Deleted listings: only admins can view
        if (listing.Status == ListingStatus.Deleted && !request.IsAdmin)
        {
            throw new NotFoundException($"Listing {request.ListingId} not found.");
        }

        // Non-owners can only see Active listings (GEN-API-07: 404 not 403 for private resources)
        bool isOwner = request.RequestingUserId.HasValue && request.RequestingUserId == listing.OwnerId;
        if (!isOwner && !request.IsAdmin && listing.Status != ListingStatus.Active)
        {
            throw new NotFoundException($"Listing {request.ListingId} not found.");
        }

        var photos = await photoRepo.GetByListingAsync(listing.Id, ct);

        // Generate signed URLs — 5 min expiry (GEN-SEC-04)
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
            AddressLine: listing.AddressLine,
            ReraNumber: isOwner || request.IsAdmin ? listing.ReraNumber : null,
            PhotoCount: listing.PhotoCount,
            Photos: photoDtos,
            SubmittedAt: listing.SubmittedAt,
            ApprovedAt: listing.ApprovedAt,
            RejectedAt: listing.RejectedAt,
            RejectionReason: isOwner || request.IsAdmin ? listing.RejectionReason : null,
            CreatedAt: listing.CreatedAt,
            UpdatedAt: listing.UpdatedAt);
    }
}
