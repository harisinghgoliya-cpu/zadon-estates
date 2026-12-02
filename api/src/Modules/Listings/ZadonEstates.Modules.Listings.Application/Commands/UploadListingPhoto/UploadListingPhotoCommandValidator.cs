using FluentValidation;

namespace ZadonEstates.Modules.Listings.Application.Commands.UploadListingPhoto;

/// <summary>
/// Validates UploadListingPhotoCommand.
/// LST-T05: photo must be image/jpeg, image/png, or image/webp.
/// </summary>
public sealed class UploadListingPhotoCommandValidator : AbstractValidator<UploadListingPhotoCommand>
{
    public UploadListingPhotoCommandValidator()
    {
        RuleFor(x => x.ListingId)
            .NotEmpty().WithMessage("ListingId is required.");

        RuleFor(x => x.ActorId)
            .NotEmpty().WithMessage("ActorId is required.");

        // LST-T05: only jpeg, png, webp accepted
        RuleFor(x => x.ContentType)
            .Must(ct => ct is "image/jpeg" or "image/png" or "image/webp")
            .WithErrorCode("LST_INVALID_PHOTO_TYPE")
            .WithMessage("Photo must be JPEG, PNG or WebP. (LST-T05)");

        RuleFor(x => x.FileName)
            .NotEmpty().WithMessage("FileName is required.");

        RuleFor(x => x.SortOrder)
            .GreaterThanOrEqualTo(0).WithMessage("SortOrder must be >= 0.");
    }
}
