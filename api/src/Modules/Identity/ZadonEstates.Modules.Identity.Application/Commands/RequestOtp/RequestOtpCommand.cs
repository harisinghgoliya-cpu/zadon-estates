using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Identity.Application.Commands.RequestOtp;

// IDN-R01: request OTP for phone sign-in
public sealed record RequestOtpCommand(string Phone) : ICommand<RequestOtpResult>;

public sealed record RequestOtpResult(bool Success);
