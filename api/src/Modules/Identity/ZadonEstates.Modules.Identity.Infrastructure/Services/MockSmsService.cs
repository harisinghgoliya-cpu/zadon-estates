using Microsoft.Extensions.Logging;
using ZadonEstates.Modules.Identity.Application.Abstractions;

namespace ZadonEstates.Modules.Identity.Infrastructure.Services;

// Mock SMS service for Development/Test environments.
// Replace with MSG91 or similar in production.
// LOG-07: logs provider + operation + outcome only — NEVER logs OTP or phone (LOG-04)
internal sealed partial class MockSmsService(ILogger<MockSmsService> logger) : ISmsService
{
    // CA1848: pre-compiled log delegate
    [LoggerMessage(Level = LogLevel.Information, Message = "OTP queued. Provider=Mock Operation=SendOtp Outcome=Queued")]
    private static partial void LogOtpQueued(ILogger logger);

    public Task SendOtpAsync(string phoneE164, string otp, CancellationToken ct)
    {
        // LOG-04: NEVER log otp or phoneE164 here
        LogOtpQueued(logger);

        // Dev convenience only — not compiled in Release builds
#if DEBUG
        Console.WriteLine($"[DEV OTP] {otp}");
#endif
        return Task.CompletedTask;
    }
}
