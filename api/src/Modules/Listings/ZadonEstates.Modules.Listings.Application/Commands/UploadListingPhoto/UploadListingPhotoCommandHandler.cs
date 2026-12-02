using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ZadonEstates.Modules.Listings.Application.Abstractions;
using ZadonEstates.Modules.Listings.Domain.Entities;
using ZadonEstates.Shared.Application.Audit;
using ZadonEstates.Shared.Application.CQRS;
using ZadonEstates.Shared.Application.Exceptions;

namespace ZadonEstates.Modules.Listings.Application.Commands.UploadListingPhoto;

/// <summary>
/// Handler for UploadListingPhotoCommand.
/// LST-R14, LST-T05: owner only, Draft/PendingReview only, max photos from config.
/// GEN-SEC-04: returns 5-min signed URL after upload.
/// GEN-ARC-08: limits from IConfiguration, never hard-coded.
/// </summary>
internal sealed partial class UploadListingPhotoCommandHandler(
    IListingRepository listingRepo,
    IPhotoRepository photoRepo,
    IPhotoStorageService photoStorage,
    IListingsUnitOfWork uow,
    IAuditWriter auditWriter,
    IConfiguration config,
    TimeProvider time,
    ILogger<UploadListingPhotoCommandHandler> logger)
    : ICommandHandler<UploadListingPhotoCommand, UploadListingPhotoResultDto>
{
    [LoggerMessage(Level = LogLevel.Information,
        Message = "Photo uploaded. Module=Listings Operation=UploadListingPhoto ListingId={ListingId} PhotoId={PhotoId} ActorId={ActorId}")]
    private static partial void LogPhotoUploaded(ILogger logger, Guid listingId, Guid photoId, Guid actorId);

    public async Task<UploadListingPhotoResultDto> Handle(UploadListingPhotoCommand request, CancellationToken ct)
    {
        var now = time.GetUtcNow();

        // Load listing and verify ownership (GEN-API-09: 404 not 403 for other users' listings)
        var listing = await listingRepo.FindByIdAsync(request.ListingId, ct);
        if (listing is null || listing.OwnerId != request.ActorId)
        {
            throw new NotFoundException($"Listing {request.ListingId} not found.");
        }

        // Owner may upload photos only in Draft or PendingReview (LST-R14)
        if (listing.Status is not (ListingStatus.Draft or ListingStatus.PendingReview))
        {
            throw new DomainValidationException("LST_INVALID_STATE_TRANSITION",
                "Photos can only be uploaded when the listing is in Draft or PendingReview state.");
        }

        // GEN-ARC-08: max photos from config (default 10)
        var maxPhotos = config.GetValue<int>("Listings:MaxPhotosPerListing", 10);
        var photoCount = (await photoRepo.GetByListingAsync(listing.Id, ct)).Count;
        if (photoCount >= maxPhotos)
        {
            throw new DomainValidationException("LST_MAX_PHOTOS_EXCEEDED",
                $"A listing may have at most {maxPhotos} photos.");
        }

        // Upload to storage (MockPhotoStorageService in dev; GEN-SEC-04)
        var blobPath = await photoStorage.UploadPhotoAsync(request.PhotoStream, request.ContentType, listing.Id, ct);

        // First photo becomes primary
        var isPrimary = photoCount == 0;
        var photo = ListingPhoto.Create(listing.Id, blobPath, request.SortOrder, isPrimary, now);
        await photoRepo.AddAsync(photo, ct);

        // Increment photo count on listing aggregate (LST-R14)
        listing.AddPhoto(now);

        // AUD: write audit event in same transaction (AUD-01)
        await auditWriter.WriteAsync(new AuditEvent(
            EventName: "listing.photo_uploaded",
            Module: "Listings",
            EntityId: listing.Id,
            EntityType: "Listing",
            ActorId: request.ActorId,
            CityId: listing.CityId,
            Reason: null
        ), ct);

        await uow.SaveChangesAsync(ct);

        // Return 5-minute signed URL (GEN-SEC-04) — regenerate after save, never stored
        var signedUrl = await photoStorage.GetSignedUrlAsync(blobPath, ct);

        LogPhotoUploaded(logger, listing.Id, photo.Id, request.ActorId);

        return new UploadListingPhotoResultDto(photo.Id, signedUrl);
    }
}
