using Microsoft.Extensions.Logging;
using ZadonEstates.Modules.Identity.Application.Abstractions;

namespace ZadonEstates.Modules.Identity.Infrastructure.Services;

// IDN-R01: Dev/test fallback — writes OTP to console only, never to structured log
// LOG-04: Never log OTP value or phone number
internal sealed partial class ConsoleSmsService(ILogger<ConsoleSmsService> logger) : ISmsSender
{
    [LoggerMessage(Level = LogLevel.Information, Message = "SMS sent via Console provider. Provider=Console Outcome=Logged")]
    private static partial void LogSent(ILogger logger);

    public Task<bool> SendAsync(string phone, string message, CancellationToken ct = default)
    {
        // LOG-04: log that OTP was "sent" but NOT the OTP value or phone number
        LogSent(logger);

        // Write to console so dev can read OTP during development
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"[DEV SMS] {message}");
        Console.ResetColor();

        return Task.FromResult(true);
    }
}
