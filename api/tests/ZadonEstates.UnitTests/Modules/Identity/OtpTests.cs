namespace ZadonEstates.UnitTests.Modules.Identity;

/// <summary>
/// Test stubs for OTP business rules (IDN-R02, IDN-R03)
/// These will be implemented fully in Sprint 1 when the OTP service is built.
/// </summary>
public class OtpTests
{
    // IDN-R02: OTP is 6 digits, valid 5 min, single use
    [Fact(Skip = "Implement in Sprint 1 — requires IOtpService")]
    public void IDN_T04_ValidOtp_WithinExpiry_ReturnsTokens() { }

    // IDN-T05: OTP expired after 5 min
    [Fact(Skip = "Implement in Sprint 1 — requires IOtpService")]
    public void IDN_T05_CorrectOtp_AfterExpiry_Returns422OtpExpired() { }

    // IDN-T06: Same OTP used twice
    [Fact(Skip = "Implement in Sprint 1 — requires IOtpService")]
    public void IDN_T06_OtpUsedTwice_SecondCall_Returns422OtpInvalid() { }

    // IDN-T03: 4th OTP request within 15 min → 429
    [Fact(Skip = "Implement in Sprint 1 — requires IOtpService")]
    public void IDN_T03_FourthOtpRequest_Within15Min_Returns429RateLimited() { }

    // IDN-T07: 5 wrong OTPs → locked 30 min
    [Fact(Skip = "Implement in Sprint 1 — requires IOtpService")]
    public void IDN_T07_FiveWrongOtps_PhoneLockedFor30Min() { }

    // IDN-T17: Aadhaar number must NEVER appear in DB, logs, or API
    [Fact(Skip = "Implement as PII scan test in Sprint 2 — requires test infrastructure")]
    public void IDN_T17_AadhaarNumber_NeverAppearsInDbOrLogs() { }
}
