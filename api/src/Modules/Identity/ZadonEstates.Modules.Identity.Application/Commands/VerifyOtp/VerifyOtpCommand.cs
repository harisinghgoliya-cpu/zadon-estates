using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Identity.Application.Commands.VerifyOtp;

// IDN-R01: verify OTP and issue JWT tokens
public sealed record VerifyOtpCommand(
    string Phone,
    string Otp,
    string DeviceId,
    string? DeviceName,
    string ConsentVersion) : ICommand<VerifyOtpResult>;

public sealed record VerifyOtpResult(
    string AccessToken,
    string RefreshToken,
    DateTimeOffset ExpiresAt,
    bool IsNewUser,
    Guid UserId);
