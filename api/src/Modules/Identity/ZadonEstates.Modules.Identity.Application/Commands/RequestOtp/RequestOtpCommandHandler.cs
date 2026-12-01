using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Logging;
using ZadonEstates.Modules.Identity.Application.Abstractions;
using ZadonEstates.Modules.Identity.Domain.Entities;
using ZadonEstates.Shared.Application.CQRS;
using ZadonEstates.Shared.Application.Exceptions;

namespace ZadonEstates.Modules.Identity.Application.Commands.RequestOtp;

// IDN-R01, IDN-R02, IDN-R03
internal sealed partial class RequestOtpCommandHandler(
    IPhoneCryptoService phoneCrypto,
    IOtpRepository otpRepo,
    ISmsService sms,
    TimeProvider time,
    ILogger<RequestOtpCommandHandler> logger)
    : ICommandHandler<RequestOtpCommand, RequestOtpResult>
{
    // CA1848: pre-compiled log delegates (LOG-07: logs outcome, never PII)
    [LoggerMessage(Level = LogLevel.Warning, Message = "OTP rate limit reached. Module=Identity Operation=RequestOtp Outcome=RateLimited")]
    private static partial void LogRateLimited(ILogger logger);

    [LoggerMessage(Level = LogLevel.Warning, Message = "OTP daily rate limit reached. Module=Identity Operation=RequestOtp Outcome=DailyLimitReached")]
    private static partial void LogDailyLimitReached(ILogger logger);

    [LoggerMessage(Level = LogLevel.Information, Message = "OTP queued. Module=Identity Operation=RequestOtp Outcome=Sent")]
    private static partial void LogOtpSent(ILogger logger);

    public async Task<RequestOtpResult> Handle(RequestOtpCommand request, CancellationToken ct)
    {
        var now = time.GetUtcNow();
        var phoneHash = phoneCrypto.Hash(request.Phone);

        // IDN-R03: max 3 sends per 15 min
        var windowStart = now.AddMinutes(-15);
        var sendsInWindow = await otpRepo.CountSendsInWindowAsync(phoneHash, windowStart, ct);
        if (sendsInWindow >= 3)
        {
            LogRateLimited(logger);
            throw new ConflictException("COMMON_RATE_LIMITED", "OTP send limit reached. Try again after 15 minutes.");
        }

        // IDN-R03: max 10 per day
        var dayStart = new DateTimeOffset(now.Date, TimeSpan.Zero);
        var sendsToday = await otpRepo.CountSendsTodayAsync(phoneHash, dayStart, ct);
        if (sendsToday >= 10)
        {
            LogDailyLimitReached(logger);
            throw new ConflictException("COMMON_RATE_LIMITED", "Daily OTP limit reached. Try again tomorrow.");
        }

        // IDN-R02: Generate cryptographically secure 6-digit OTP
        var otp = GenerateOtp();
        var otpHash = HashOtp(otp);
        var record = OtpRecord.Create(phoneHash, otpHash, now);

        await otpRepo.AddAsync(record, ct);
        await otpRepo.AddSendLogAsync(OtpSendLog.Create(phoneHash, now), ct);

        // GEN-ARC-07 exception: OTP send is synchronous — user is waiting
        await sms.SendOtpAsync(request.Phone, otp, ct);

        LogOtpSent(logger);

        return new RequestOtpResult(true);
    }

    private static string GenerateOtp()
    {
        var bytes = new byte[4];
        RandomNumberGenerator.Fill(bytes);
        var value = BitConverter.ToUInt32(bytes, 0) % 1_000_000;
        return value.ToString("D6", System.Globalization.CultureInfo.InvariantCulture); // CA1305
    }

    internal static string HashOtp(string otp)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(otp));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}
