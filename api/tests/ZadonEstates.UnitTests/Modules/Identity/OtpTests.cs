using FluentAssertions;
using Microsoft.Extensions.Time.Testing;
using ZadonEstates.Modules.Identity.Domain.Entities;

namespace ZadonEstates.UnitTests.Modules.Identity;

/// <summary>
/// Unit tests for OTP domain logic.
/// Rules covered: IDN-R02, IDN-R03
/// Scenarios covered: IDN-T05, IDN-T06, IDN-T07
/// </summary>
public class OtpTests
{
    private static OtpRecord CreateRecord(DateTimeOffset now, string otpHash = "abc123")
    {
        return OtpRecord.Create(phoneHash: "phonehash", otpHash: otpHash, now: now);
    }

    // IDN-T05 / IDN-R02: OTP expired after 5 min
    [Fact]
    public void IDN_T05_CorrectOtp_AfterExpiry_IsExpired()
    {
        var fake = new FakeTimeProvider();
        var now = fake.GetUtcNow();
        var record = CreateRecord(now);

        fake.Advance(TimeSpan.FromMinutes(5).Add(TimeSpan.FromSeconds(1)));
        var later = fake.GetUtcNow();

        record.IsExpired(later).Should().BeTrue();
    }

    // IDN-R02: OTP not yet expired within 5 min
    [Fact]
    public void IDN_R02_OtpWithin5Min_IsNotExpired()
    {
        var now = DateTimeOffset.UtcNow;
        var record = CreateRecord(now);

        record.IsExpired(now.AddMinutes(4).AddSeconds(59)).Should().BeFalse();
    }

    // IDN-T06 / IDN-R02: Same OTP used twice — second MarkUsed returns false
    [Fact]
    public void IDN_T06_OtpUsedTwice_SecondMarkUsedReturnsFalse()
    {
        var now = DateTimeOffset.UtcNow;
        var record = CreateRecord(now);

        record.MarkUsed(now).Should().BeTrue();
        record.MarkUsed(now).Should().BeFalse(); // IDN-R02: single use
    }

    // IDN-R02: MarkUsed on expired OTP returns false
    [Fact]
    public void IDN_R02_MarkUsed_AfterExpiry_ReturnsFalse()
    {
        var now = DateTimeOffset.UtcNow;
        var record = CreateRecord(now);
        var expired = now.AddMinutes(6);

        record.MarkUsed(expired).Should().BeFalse();
    }

    // IDN-T07 / IDN-R03: 5 wrong OTPs → record is locked
    [Fact]
    public void IDN_T07_FiveWrongAttempts_RecordIsLocked()
    {
        var now = DateTimeOffset.UtcNow;
        var record = CreateRecord(now);

        bool lockedAfterFifth = false;
        for (int i = 0; i < 5; i++)
        {
            lockedAfterFifth = record.RecordFailedAttempt(now);
        }

        lockedAfterFifth.Should().BeTrue();
        record.IsLocked(now.AddSeconds(1)).Should().BeTrue();
    }

    // IDN-R03: Fewer than 5 attempts does NOT lock
    [Fact]
    public void IDN_R03_FourWrongAttempts_NotLocked()
    {
        var now = DateTimeOffset.UtcNow;
        var record = CreateRecord(now);

        for (int i = 0; i < 4; i++)
        {
            record.RecordFailedAttempt(now);
        }

        record.IsLocked(now.AddSeconds(1)).Should().BeFalse();
    }

    // IDN-R03: Lock expires after 30 min
    [Fact]
    public void IDN_R03_LockExpires_After30Min()
    {
        var now = DateTimeOffset.UtcNow;
        var record = CreateRecord(now);

        for (int i = 0; i < 5; i++)
        {
            record.RecordFailedAttempt(now);
        }

        record.IsLocked(now.AddMinutes(31)).Should().BeFalse();
    }

    // IDN-R02: New OtpRecord has ExpiresAt = now + 5 min
    [Fact]
    public void IDN_R02_NewOtpRecord_ExpiresAt5MinFromCreation()
    {
        var now = DateTimeOffset.UtcNow;
        var record = OtpRecord.Create("hash", "otphash", now);

        record.ExpiresAt.Should().Be(now.AddMinutes(5));
    }
}
