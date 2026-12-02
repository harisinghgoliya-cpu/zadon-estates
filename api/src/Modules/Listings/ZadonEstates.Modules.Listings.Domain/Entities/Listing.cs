using ZadonEstates.Shared.Domain.Entities;
using ZadonEstates.Shared.Domain.Exceptions;

namespace ZadonEstates.Modules.Listings.Domain.Entities;

// GEN-STATE-01: state machine — transitions are domain methods only
// LST-R04: Draft → PendingReview → Active → Inactive → Deleted
public sealed class Listing : BaseEntity
{
    public Guid OwnerId { get; private set; }           // identity.users.id
    public Guid CityId { get; private set; }
    public Guid LocalityId { get; private set; }
    public Guid? LandmarkId { get; private set; }
    public ListingType Type { get; private set; }
    public ListingStatus Status { get; private set; } = ListingStatus.Draft;

    // LST-R08: title 10–100, description 50–2000 (validated in command validator)
    public string Title { get; private set; } = default!;
    public string Description { get; private set; } = default!;

    // LST-R02: price in paise (never float)
    public long PriceInPaise { get; private set; }

    // LST-R03: area in sq metres + original
    public decimal AreaInSqMetres { get; private set; }
    public decimal OriginalAreaValue { get; private set; }
    public AreaUnit OriginalAreaUnit { get; private set; }

    // Address
    public string? AddressLine { get; private set; }

    // GEN-VAL-04: PostGIS point (stored as lat/lng for now, PostGIS polygon Sprint 9)
    public double? Latitude { get; private set; }
    public double? Longitude { get; private set; }

    // Photos: count tracked here, actual files in ListingPhoto child entity
    // LST-R14: 3–20 photos required at submit time
    public int PhotoCount { get; private set; }

    // RERA (LST-R05)
    public string? ReraNumber { get; private set; }

    // State machine timestamps
    public DateTimeOffset? SubmittedAt { get; private set; }
    public DateTimeOffset? ApprovedAt { get; private set; }
    public DateTimeOffset? RejectedAt { get; private set; }
    public string? RejectionReason { get; private set; }

    private Listing() { }

    public static Listing Create(
        Guid ownerId, Guid cityId, Guid localityId, Guid? landmarkId,
        ListingType type, string title, string description,
        long priceInPaise, decimal areaSqM, decimal origAreaValue, AreaUnit origUnit,
        string? addressLine, string? reraNumber, DateTimeOffset now,
        double? latitude = null, double? longitude = null)
    {
        return new Listing
        {
            OwnerId = ownerId,
            CityId = cityId,
            LocalityId = localityId,
            LandmarkId = landmarkId,
            Type = type,
            Status = ListingStatus.Draft,
            Title = title,
            Description = description,
            PriceInPaise = priceInPaise,
            AreaInSqMetres = areaSqM,
            OriginalAreaValue = origAreaValue,
            OriginalAreaUnit = origUnit,
            AddressLine = addressLine,
            ReraNumber = reraNumber,
            Latitude = latitude,
            Longitude = longitude,
            PhotoCount = 0,
            CreatedAt = now,
            UpdatedAt = now,
        };
    }

    /// <summary>
    /// Update geo-coordinates. Validation (boundary check) must be performed in the
    /// command handler before calling this method. (GEN-VAL-04)
    /// </summary>
    public void UpdateCoordinates(double? latitude, double? longitude, DateTimeOffset now)
    {
        Latitude = latitude;
        Longitude = longitude;
        UpdatedAt = now;
    }

    // State machine transitions (GEN-STATE-01: unlisted transition throws)

    /// <summary>Draft → PendingReview. Requires at least 3 photos (LST-R14, LST-T05, LST-T06, LST-T07).</summary>
    public void SubmitForReview(DateTimeOffset now)
    {
        EnsureStatus(ListingStatus.Draft, "SubmitForReview");
        // LST-T05/T06: min 3 photos required
        if (PhotoCount < 3)
        {
            throw new DomainValidationException("LST_INSUFFICIENT_PHOTOS",
                "At least 3 photos are required to submit a listing for review.");
        }

        Status = ListingStatus.PendingReview;
        SubmittedAt = now;
        UpdatedAt = now;
    }

    /// <summary>PendingReview → Active. Admin only — permission enforced in handler (LST-R12).</summary>
    public void Approve(DateTimeOffset now)
    {
        EnsureStatus(ListingStatus.PendingReview, "Approve");
        Status = ListingStatus.Active;
        ApprovedAt = now;
        UpdatedAt = now;
    }

    /// <summary>PendingReview → Draft. Admin only — permission enforced in handler (LST-R13).</summary>
    public void Reject(string reason, DateTimeOffset now)
    {
        EnsureStatus(ListingStatus.PendingReview, "Reject");
        Status = ListingStatus.Draft;
        RejectionReason = reason;
        RejectedAt = now;
        UpdatedAt = now;
    }

    /// <summary>Active → Inactive. Owner only — permission enforced in handler (LST-T10).</summary>
    public void Deactivate(DateTimeOffset now)
    {
        EnsureStatus(ListingStatus.Active, "Deactivate");
        Status = ListingStatus.Inactive;
        UpdatedAt = now;
    }

    /// <summary>Inactive → Active. Owner only — permission enforced in handler (LST-T11).</summary>
    public void Reactivate(DateTimeOffset now)
    {
        EnsureStatus(ListingStatus.Inactive, "Reactivate");
        Status = ListingStatus.Active;
        UpdatedAt = now;
    }

    /// <summary>Any non-Deleted → Deleted (soft delete via BaseEntity).</summary>
    public void Delete(Guid deletedBy, DateTimeOffset now)
    {
        if (Status is ListingStatus.Deleted)
        {
            throw new DomainValidationException("LST_INVALID_STATE_TRANSITION",
                "Cannot Delete from Deleted.");
        }

        Status = ListingStatus.Deleted;
        IsDeleted = true;
        DeletedAt = now;
        DeletedBy = deletedBy;
        UpdatedAt = now;
    }

    /// <summary>
    /// Full field update — allowed for Draft and PendingReview (LST-R10).
    /// For Active listings use UpdateMinorFields.
    /// </summary>
    public void UpdateAllFields(
        string title, string description, long priceInPaise,
        decimal areaSqM, decimal origAreaValue, AreaUnit origUnit,
        string? addressLine, DateTimeOffset now)
    {
        if (Status is not (ListingStatus.Draft or ListingStatus.PendingReview))
        {
            throw new DomainValidationException("LST_INVALID_STATE_TRANSITION",
                "Full update is only allowed in Draft or PendingReview state.");
        }

        Title = title;
        Description = description;
        PriceInPaise = priceInPaise;
        AreaInSqMetres = areaSqM;
        OriginalAreaValue = origAreaValue;
        OriginalAreaUnit = origUnit;
        AddressLine = addressLine;
        UpdatedAt = now;
    }

    /// <summary>
    /// Minor edits allowed on Active listings: description, price (LST-R10).
    /// </summary>
    public void UpdateMinorFields(string description, long priceInPaise, DateTimeOffset now)
    {
        if (Status != ListingStatus.Active)
        {
            throw new DomainValidationException("LST_INVALID_STATE_TRANSITION",
                "Minor update is only allowed on Active listings. Use UpdateAllFields for Draft/PendingReview.");
        }

        Description = description;
        PriceInPaise = priceInPaise;
        UpdatedAt = now;
    }

    public void AddPhoto(DateTimeOffset now)
    {
        PhotoCount++;
        UpdatedAt = now;
    }

    public void RemovePhoto(DateTimeOffset now)
    {
        PhotoCount = Math.Max(0, PhotoCount - 1);
        UpdatedAt = now;
    }

    private void EnsureStatus(ListingStatus required, string operation)
    {
        if (Status != required)
        {
            throw new DomainValidationException("LST_INVALID_STATE_TRANSITION",
                $"Cannot {operation} from {Status}. Required status: {required}.");
        }
    }
}

// LST-R01
public enum ListingType { Plot, Flat, House, Land }

// LST-R04
public enum ListingStatus { Draft, PendingReview, Active, Inactive, Deleted }

// LST-R03
public enum AreaUnit { SqMetres, SqFt, Gaj, Bigha, Biswa, Acre }
