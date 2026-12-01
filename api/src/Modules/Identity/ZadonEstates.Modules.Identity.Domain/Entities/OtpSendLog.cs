using ZadonEstates.Shared.Domain.Entities;

namespace ZadonEstates.Modules.Identity.Domain.Entities;

// Tracks OTP send events for IDN-R03 rate limiting (3/15 min, 10/day)
public sealed class OtpSendLog : BaseEntity
{
    public string PhoneHash { get; private set; } = default!;
    public DateTimeOffset SentAt { get; private set; }

    private OtpSendLog() { }

    public static OtpSendLog Create(string phoneHash, DateTimeOffset now)
    {
        return new OtpSendLog { PhoneHash = phoneHash, SentAt = now, CreatedAt = now, UpdatedAt = now };
    }
}
