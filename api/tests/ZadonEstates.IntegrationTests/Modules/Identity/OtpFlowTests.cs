using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using ZadonEstates.IntegrationTests.Infrastructure;

namespace ZadonEstates.IntegrationTests.Modules.Identity;

/// <summary>
/// Integration tests for the phone OTP sign-in flow.
/// Each test runs against a real Postgres container and the full ASP.NET pipeline.
/// Rules: IDN-R01 to IDN-R04, IDN-R10 to IDN-R12, GEN-SEC-03, GEN-VAL-02
/// Scenarios: IDN-T01, IDN-T02, IDN-T03, IDN-T04, IDN-T05, IDN-T06, IDN-T07, IDN-T08
/// </summary>
[Collection("Integration")]
public sealed class OtpFlowTests(ZadonEstatesWebFactory factory) : IClassFixture<ZadonEstatesWebFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    private static object OtpRequest(string phone)
    {
        return new { phone };
    }

    private static object OtpVerify(string phone, string otp, string deviceId = "device-1", string consent = "privacy-v1")
    {
        return new { phone, otp, deviceId, consentVersion = consent };
    }

    // IDN-T01: Valid Indian mobile requests OTP → 200, SMS queued
    [Fact]
    public async Task IDN_T01_ValidIndianMobile_RequestsOtp_Returns200()
    {
        var response = await _client.PostAsJsonAsync("/api/v1/identity/otp/request",
            OtpRequest("+919829012345"));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    // IDN-T01: OTP is captured by SMS double and stored (hash in DB via successful verify)
    [Fact]
    public async Task IDN_T01_OtpIsCaptured_BySmsDouble()
    {
        var phone = "+919829011101";
        await _client.PostAsJsonAsync("/api/v1/identity/otp/request", OtpRequest(phone));

        var capturedOtp = factory.SmsCapture.GetLastOtp(phone);
        capturedOtp.Should().NotBeNullOrEmpty()
            .And.MatchRegex(@"^\d{6}$"); // IDN-R02: exactly 6 digits
    }

    // IDN-T02: Non-Indian number → 400 COMMON_VALIDATION_FAILED
    [Theory]
    [InlineData("+449829012345")]   // non-Indian
    [InlineData("+91123456789")]    // 9 digits
    [InlineData("9829012345")]      // no country code
    [InlineData("abcdefghijk")]     // letters
    public async Task IDN_T02_InvalidPhoneNumber_Returns400WithValidationFailed(string phone)
    {
        var response = await _client.PostAsJsonAsync("/api/v1/identity/otp/request", OtpRequest(phone));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var body = await response.Content.ReadFromJsonAsync<ApiErrorResponse>();
        body!.Code.Should().Be("COMMON_VALIDATION_FAILED");
    }

    // IDN-T03: 4th OTP request within 15 min → 429 COMMON_RATE_LIMITED
    [Fact]
    public async Task IDN_T03_FourthOtpRequest_Within15Min_Returns429RateLimited()
    {
        var phone = "+919829099901";

        for (int i = 0; i < 3; i++)
        {
            await _client.PostAsJsonAsync("/api/v1/identity/otp/request", OtpRequest(phone));
        }

        var response = await _client.PostAsJsonAsync("/api/v1/identity/otp/request", OtpRequest(phone));

        response.StatusCode.Should().Be(HttpStatusCode.TooManyRequests);
        var body = await response.Content.ReadFromJsonAsync<ApiErrorResponse>();
        body!.Code.Should().Be("COMMON_RATE_LIMITED");
    }

    // IDN-T04: Correct OTP within 5 min → tokens issued, no error
    [Fact]
    public async Task IDN_T04_CorrectOtp_WithinExpiry_Returns200WithTokens()
    {
        var phone = "+919829099902";
        await _client.PostAsJsonAsync("/api/v1/identity/otp/request", OtpRequest(phone));

        var otp = factory.SmsCapture.GetLastOtp(phone)!;
        var response = await _client.PostAsJsonAsync("/api/v1/identity/otp/verify",
            OtpVerify(phone, otp));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<VerifyOtpResponse>();
        body!.AccessToken.Should().NotBeNullOrEmpty();
        body.RefreshToken.Should().NotBeNullOrEmpty();
    }

    // IDN-T05: Correct OTP after 5 min → 422 IDN_OTP_EXPIRED
    [Fact]
    public async Task IDN_T05_CorrectOtp_AfterExpiry_Returns422OtpExpired()
    {
        var phone = "+919829099903";
        await _client.PostAsJsonAsync("/api/v1/identity/otp/request", OtpRequest(phone));
        var otp = factory.SmsCapture.GetLastOtp(phone)!;

        // Advance clock past 5 min expiry (IDN-R02)
        factory.FakeTime.Advance(TimeSpan.FromMinutes(6));

        var response = await _client.PostAsJsonAsync("/api/v1/identity/otp/verify",
            OtpVerify(phone, otp));

        response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
        var body = await response.Content.ReadFromJsonAsync<ApiErrorResponse>();
        body!.Code.Should().Be("IDN_OTP_EXPIRED");

        // Reset clock for other tests
        factory.FakeTime.Advance(TimeSpan.FromMinutes(-6));
    }

    // IDN-T06: Same OTP used twice → second call 422 IDN_OTP_INVALID
    [Fact]
    public async Task IDN_T06_OtpUsedTwice_SecondCall_Returns422OtpInvalid()
    {
        var phone = "+919829099904";
        await _client.PostAsJsonAsync("/api/v1/identity/otp/request", OtpRequest(phone));
        var otp = factory.SmsCapture.GetLastOtp(phone)!;

        // First verify succeeds
        await _client.PostAsJsonAsync("/api/v1/identity/otp/verify", OtpVerify(phone, otp));

        // Second verify with same OTP
        var response = await _client.PostAsJsonAsync("/api/v1/identity/otp/verify",
            OtpVerify(phone, otp));

        response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
        var body = await response.Content.ReadFromJsonAsync<ApiErrorResponse>();
        body!.Code.Should().Be("IDN_OTP_INVALID");
    }

    // IDN-T07: 5 wrong OTPs → locked 30 min, 429 IDN_OTP_LOCKED
    [Fact]
    public async Task IDN_T07_FiveWrongOtps_PhoneLockedFor30Min_Returns429OtpLocked()
    {
        var phone = "+919829099905";
        await _client.PostAsJsonAsync("/api/v1/identity/otp/request", OtpRequest(phone));

        for (int i = 0; i < 5; i++)
        {
            await _client.PostAsJsonAsync("/api/v1/identity/otp/verify",
                OtpVerify(phone, "000000"));
        }

        var response = await _client.PostAsJsonAsync("/api/v1/identity/otp/verify",
            OtpVerify(phone, "000000"));

        response.StatusCode.Should().Be(HttpStatusCode.TooManyRequests);
        var body = await response.Content.ReadFromJsonAsync<ApiErrorResponse>();
        body!.Code.Should().Be("IDN_OTP_LOCKED");
    }

    // IDN-T08: Refresh token reused after rotation → all device sessions revoked
    [Fact]
    public async Task IDN_T08_RefreshTokenReusedAfterRotation_Returns422()
    {
        var phone = "+919829099906";
        await _client.PostAsJsonAsync("/api/v1/identity/otp/request", OtpRequest(phone));
        var otp = factory.SmsCapture.GetLastOtp(phone)!;

        var verifyResp = await _client.PostAsJsonAsync("/api/v1/identity/otp/verify",
            OtpVerify(phone, otp, deviceId: "device-refresh-test"));
        var tokens = await verifyResp.Content.ReadFromJsonAsync<VerifyOtpResponse>();

        // First refresh — rotates token, issues new one
        var firstRefresh = await _client.PostAsJsonAsync("/api/v1/identity/token/refresh",
            new { refreshToken = tokens!.RefreshToken, deviceId = "device-refresh-test" });
        firstRefresh.StatusCode.Should().Be(HttpStatusCode.OK);

        // Reuse the original (now revoked) token → 422 (DomainValidationException)
        var reuseResp = await _client.PostAsJsonAsync("/api/v1/identity/token/refresh",
            new { refreshToken = tokens.RefreshToken, deviceId = "device-refresh-test" });
        reuseResp.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
    }
}

// Response DTOs for deserialization in tests
internal sealed record ApiErrorResponse(
    string? Type,
    string? Title,
    int Status,
    string? Code,
    string? Detail,
    string? TraceId);

internal sealed record VerifyOtpResponse(
    string AccessToken,
    string RefreshToken,
    DateTimeOffset ExpiresAt,
    bool IsNewUser,
    Guid UserId);
