using System.Net.Http.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ZadonEstates.Modules.Identity.Application.Abstractions;

namespace ZadonEstates.Modules.Identity.Infrastructure.Services;

// IDN-R01: Real MSG91 SMS provider for India
// GEN-SEC-01: API key from IConfiguration only, never committed to git
// LOG-04: Never log OTP value, phone number, or API key
internal sealed partial class Msg91SmsService(
    HttpClient httpClient,
    IConfiguration config,
    ILogger<Msg91SmsService> logger) : ISmsSender
{
    [LoggerMessage(Level = LogLevel.Information, Message = "SMS sent. Provider=Msg91 Outcome={Outcome} StatusCode={StatusCode}")]
    private static partial void LogSent(ILogger logger, string outcome, int statusCode);

    [LoggerMessage(Level = LogLevel.Warning, Message = "SMS send failed. Provider=Msg91 Outcome=Error")]
    private static partial void LogFailed(ILogger logger, Exception ex);

    public async Task<bool> SendAsync(string phone, string message, CancellationToken ct = default)
    {
        // phone is +91XXXXXXXXXX — MSG91 wants 91XXXXXXXXXX (no +)
        var mobile = phone.TrimStart('+');

        var templateId = config["Sms:Msg91:TemplateId"]
            ?? throw new InvalidOperationException("Sms:Msg91:TemplateId not configured");

        // Extract OTP from message — MSG91 template is configured in the dashboard,
        // we send only the numeric OTP value in the otp field
        var otpValue = new string(message.Where(char.IsDigit).Take(6).ToArray());

        var payload = new
        {
            mobile,
            template_id = templateId,
            otp = otpValue,
        };

        try
        {
            var apiKey = config["Sms:Msg91:ApiKey"]
                ?? throw new InvalidOperationException("Sms:Msg91:ApiKey not configured");

            httpClient.DefaultRequestHeaders.Remove("authkey");
            httpClient.DefaultRequestHeaders.Add("authkey", apiKey);

            var response = await httpClient.PostAsJsonAsync(
                "https://control.msg91.com/api/v5/otp", payload, ct);

            var success = response.IsSuccessStatusCode;

            // LOG-04: log outcome only, never the OTP or phone
            LogSent(logger, success ? "Success" : "Failed", (int)response.StatusCode);

            return success;
        }
        catch (Exception ex)
        {
            LogFailed(logger, ex);
            return false;
        }
    }
}
