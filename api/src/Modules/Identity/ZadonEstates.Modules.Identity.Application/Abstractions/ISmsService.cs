namespace ZadonEstates.Modules.Identity.Application.Abstractions;

// GEN-ARC-07 exception: OTP send IS synchronous by design (user is waiting for the SMS)
// In production this will call MSG91 or similar; in tests replaced by TestSmsCaptureService
public interface ISmsService
{
    Task SendOtpAsync(string phoneE164, string otp, CancellationToken ct = default);
}
