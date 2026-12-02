using ZadonEstates.Shared.Domain.Entities;
using ZadonEstates.Shared.Domain.Exceptions;

namespace ZadonEstates.Modules.Verification.Domain.Entities;

// VER-R02, VER-R03, VER-R04, VER-R05, VER-R06, VER-R09
public sealed class KycRecord : BaseEntity
{
    public Guid UserId { get; private set; }
    public Guid CityId { get; private set; }
    public KycStatus Status { get; private set; } = KycStatus.Unverified;

    // Aadhaar — VER-R02: never store number, only DigiLocker ref + last 4
    public string? DigiLockerReferenceEncrypted { get; private set; }
    public string? AadhaarLastFour { get; private set; }  // "1234" only

    // PAN — VER-R03: encrypted
    public string? PanEncrypted { get; private set; }
    public string? PanHash { get; private set; }

    // RERA — VER-R04
    public string? ReraNumber { get; private set; }
    public bool ReraVerified { get; private set; }

    // Document blob references (not URLs — just keys/paths)
    public string? AadhaarDocKey { get; private set; }   // Azure Blob key
    public string? PanDocKey { get; private set; }

    // Admin review
    public string? ReviewNote { get; private set; }
    public Guid? ReviewedByAdminId { get; private set; }
    public DateTimeOffset? ReviewedAt { get; private set; }

    private KycRecord() { }

    /// <summary>
    /// Factory — called when a user first initiates KYC or resubmits after rejection.
    /// </summary>
    public static KycRecord Create(Guid userId, Guid cityId, DateTimeOffset now)
    {
        return new KycRecord
        {
            UserId = userId,
            CityId = cityId,
            Status = KycStatus.Unverified,
            CreatedAt = now,
            UpdatedAt = now,
        };
    }

    // VER-R06: Unverified / KycRejected → PendingKyc
    public void SubmitForReview(
        string digiLockerRefEncrypted,
        string aadhaarLast4,
        string panEncrypted,
        string panHash,
        string? reraNumber,
        string? aadhaarDocKey,
        string? panDocKey,
        DateTimeOffset now)
    {
        if (Status == KycStatus.KycVerified)
        {
            throw new DomainValidationException("VER_ALREADY_VERIFIED", "KYC is already verified.");
        }

        Status = KycStatus.PendingKyc;
        DigiLockerReferenceEncrypted = digiLockerRefEncrypted;
        AadhaarLastFour = aadhaarLast4;
        PanEncrypted = panEncrypted;
        PanHash = panHash;
        ReraNumber = reraNumber;
        AadhaarDocKey = aadhaarDocKey;
        PanDocKey = panDocKey;
        UpdatedAt = now;
    }

    // VER-R06: PendingKyc → KycVerified
    public void Approve(Guid adminId, string note, DateTimeOffset now)
    {
        if (Status != KycStatus.PendingKyc)
        {
            throw new DomainValidationException("VER_INVALID_STATE_TRANSITION",
                $"Cannot approve KYC from status {Status}.");
        }

        Status = KycStatus.KycVerified;
        ReviewedByAdminId = adminId;
        ReviewNote = note;
        ReviewedAt = now;
        UpdatedAt = now;
    }

    // VER-R06: PendingKyc → KycRejected; allows resubmit (Rejected → PendingKyc)
    public void Reject(Guid adminId, string reason, DateTimeOffset now)
    {
        if (Status != KycStatus.PendingKyc)
        {
            throw new DomainValidationException("VER_INVALID_STATE_TRANSITION",
                $"Cannot reject KYC from status {Status}.");
        }

        Status = KycStatus.KycRejected;
        ReviewedByAdminId = adminId;
        ReviewNote = reason;
        ReviewedAt = now;
        UpdatedAt = now;
    }
}

public enum KycStatus { Unverified, PendingKyc, KycVerified, KycRejected }
