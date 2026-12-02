using ZadonEstates.Modules.Identity.Application.Abstractions;

namespace ZadonEstates.IntegrationTests.Infrastructure;

/// <summary>
/// Test double for ISmsService that captures OTPs in memory.
/// Used by ZadonEstatesWebFactory to allow integration tests to retrieve the OTP.
/// </summary>
public interface ITestSmsCapture
{
    void Capture(string phoneE164, string otp);
    string? GetLastOtp(string phoneE164);
    void Clear();
}

public sealed class TestSmsCaptureService : ISmsService, ITestSmsCapture
{
    private readonly Dictionary<string, string> _otps = [];

    public void Capture(string phoneE164, string otp)
    {
        _otps[phoneE164] = otp;
    }

    public string? GetLastOtp(string phoneE164)
    {
        return _otps.GetValueOrDefault(phoneE164);
    }

    public void Clear()
    {
        _otps.Clear();
    }

    public Task SendOtpAsync(string phoneE164, string otp, CancellationToken ct)
    {
        Capture(phoneE164, otp);
        return Task.CompletedTask;
    }
}
