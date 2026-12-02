using System.Net;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using ZadonEstates.Modules.Identity.Infrastructure.Services;

namespace ZadonEstates.UnitTests.Modules.Identity;

/// <summary>
/// Unit tests for ConsoleSmsService and Msg91SmsService.
/// Rules: IDN-R01, GEN-ARC-08, GEN-SEC-01, LOG-04
/// </summary>
public class Msg91SmsServiceTests
{
    // ── helpers ─────────────────────────────────────────────────────────────

    private static IConfiguration BuildConfig(string? apiKey = "test-key", string? templateId = "tmpl1")
    {
        var dict = new Dictionary<string, string?>();
        if (apiKey is not null)
        {
            dict["Sms:Msg91:ApiKey"] = apiKey;
        }

        if (templateId is not null)
        {
            dict["Sms:Msg91:TemplateId"] = templateId;
        }

        return new ConfigurationBuilder().AddInMemoryCollection(dict).Build();
    }

    private static HttpClient BuildHttpClient(HttpStatusCode statusCode)
    {
        var handler = new StubHttpMessageHandler(statusCode);
        return new HttpClient(handler);
    }

    // ── ConsoleSmsService ────────────────────────────────────────────────────

    // IDN_R01: Console provider returns true and does not throw
    [Fact]
    public async Task IDN_R01_ConsoleSmsService_ReturnsTrue()
    {
        // Arrange
        var svc = new ConsoleSmsService(NullLogger<ConsoleSmsService>.Instance);

        // Act
        var result = await svc.SendAsync("+919829012345", "Your OTP is 123456");

        // Assert
        result.Should().BeTrue();
    }

    // ── Msg91SmsService ──────────────────────────────────────────────────────

    // IDN_R01: 200 response from MSG91 → returns true
    [Fact]
    public async Task IDN_R01_Msg91SmsService_SuccessResponse_ReturnsTrue()
    {
        // Arrange
        var config = BuildConfig();
        var http = BuildHttpClient(HttpStatusCode.OK);
        var svc = new Msg91SmsService(http, config, NullLogger<Msg91SmsService>.Instance);

        // Act
        var result = await svc.SendAsync("+919829012345", "Your OTP is 654321");

        // Assert
        result.Should().BeTrue();
    }

    // IDN_R01: non-2xx response from MSG91 → returns false (no throw)
    [Fact]
    public async Task IDN_R01_Msg91SmsService_FailureResponse_ReturnsFalse()
    {
        // Arrange
        var config = BuildConfig();
        var http = BuildHttpClient(HttpStatusCode.BadRequest);
        var svc = new Msg91SmsService(http, config, NullLogger<Msg91SmsService>.Instance);

        // Act
        var result = await svc.SendAsync("+919829012345", "Your OTP is 111111");

        // Assert
        result.Should().BeFalse();
    }

    // IDN_R01: network failure (handler throws) → returns false, does not rethrow
    [Fact]
    public async Task IDN_R01_Msg91SmsService_NetworkError_ReturnsFalse_DoesNotThrow()
    {
        // Arrange
        var config = BuildConfig();
        var handler = new ThrowingHttpMessageHandler();
        var http = new HttpClient(handler);
        var svc = new Msg91SmsService(http, config, NullLogger<Msg91SmsService>.Instance);

        // Act
        var act = async () => await svc.SendAsync("+919829012345", "Your OTP is 222222");

        // Assert — does not throw, returns false
        var result = await act.Should().NotThrowAsync();
        result.Subject.Should().BeFalse();
    }

    // ── inner helpers ────────────────────────────────────────────────────────

    private sealed class StubHttpMessageHandler(HttpStatusCode code) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            return Task.FromResult(new HttpResponseMessage(code));
        }
    }

    private sealed class ThrowingHttpMessageHandler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            throw new HttpRequestException("Simulated network failure");
        }
    }
}
