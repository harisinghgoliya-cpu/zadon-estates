using ZadonEstates.Shared.Domain.Entities;

namespace ZadonEstates.Modules.Identity.Domain.Entities;

// IDN-R02: OTP: 6 digits, valid 5 min, single use, stored hashed
// IDN-R03: Rate limits tracked via OtpSendLog; failed-attempt lock tracked here
public sealed class OtpRecord : BaseEntity
{
    // Hashed phone for lookup — never store raw phone here (LOG-04 / GEN-SEC-05)
    public string PhoneHash { get; private set; } = default!;

    // SHA-256 of the 6-digit OTP (IDN-R02)
    public string OtpHash { get; private set; } = default!;

    public DateTimeOffset ExpiresAt { get; private set; }
    public bool IsUsed { get; private set; }
    public int FailedAttempts { get; private set; }
    public DateTimeOffset? LockedUntil { get; private set; }

    private OtpRecord() { }

    public static OtpRecord Create(string phoneHash, string otpHash, DateTimeOffset now)
    {
        return new OtpRecord
        {
            PhoneHash = phoneHash,
            OtpHash = otpHash,
            ExpiresAt = now.AddMinutes(5), // IDN-R02
            IsUsed = false,
            FailedAttempts = 0,
            CreatedAt = now,
            UpdatedAt = now,
        };
    }

    // IDN-R02: single use
    public bool MarkUsed(DateTimeOffset now)
    {
        if (IsUsed || IsExpired(now))
        {
            return false;
        }

        IsUsed = true;
        UpdatedAt = now;
        return true;
    }

    public bool IsExpired(DateTimeOffset now)
    {
        return now > ExpiresAt;
    }

    // IDN-R03: 5 wrong attempts → lock 30 min
    // Returns true when the record is now locked
    public bool RecordFailedAttempt(DateTimeOffset now)
    {
        FailedAttempts++;
        UpdatedAt = now;
        if (FailedAttempts >= 5) // IDN-R03
        {
            LockedUntil = now.AddMinutes(30);
            return true;
        }

        return false;
    }

    public bool IsLocked(DateTimeOffset now)
    {
        return LockedUntil.HasValue && now < LockedUntil.Value;
    }
}
