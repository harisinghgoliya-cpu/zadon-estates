using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Listings.Application.Commands.UploadListingPhoto;

/// <summary>
/// Upload a photo for a listing. (LST-R14, LST-T05)
/// Owner only; listing must be in Draft or PendingReview.
/// Max photo size and count from configuration (GEN-ARC-08).
/// </summary>
public sealed record UploadListingPhotoCommand(
    Guid ListingId,
    Guid ActorId,
    Stream PhotoStream,
    string FileName,
    string ContentType,
    int SortOrder) : ICommand<UploadListingPhotoResultDto>;

public sealed record UploadListingPhotoResultDto(Guid PhotoId, string SignedUrl);
