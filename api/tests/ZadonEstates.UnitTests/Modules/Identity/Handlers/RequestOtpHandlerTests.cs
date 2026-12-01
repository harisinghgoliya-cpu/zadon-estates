using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;
using NSubstitute;
using ZadonEstates.Modules.Identity.Application.Abstractions;
using ZadonEstates.Modules.Identity.Application.Commands.RequestOtp;
using ZadonEstates.Modules.Identity.Domain.Entities;
using ZadonEstates.Shared.Application.Exceptions;

namespace ZadonEstates.UnitTests.Modules.Identity.Handlers;

/// <summary>
/// Unit tests for RequestOtpCommandHandler.
/// Rules: IDN-R01, IDN-R02, IDN-R03, GEN-VAL-02
/// Scenarios: IDN-T01, IDN-T03
/// </summary>
public class RequestOtpHandlerTests
{
    private readonly IPhoneCryptoService _phoneCrypto = Substitute.For<IPhoneCryptoService>();
    private readonly IOtpRepository _otpRepo = Substitute.For<IOtpRepository>();
    private readonly ISmsService _sms = Substitute.For<ISmsService>();
    private readonly FakeTimeProvider _time = new();

    private RequestOtpCommandHandler CreateHandler()
    {
        return new RequestOtpCommandHandler(_phoneCrypto, _otpRepo, _sms, _time, NullLogger<RequestOtpCommandHandler>.Instance);
    }

    // IDN-T01: Valid Indian mobile requests OTP → 200, SMS queued, OTP hash stored
    [Fact]
    public async Task IDN_T01_ValidIndianMobile_RequestsOtp_SmsQueued_OtpStored()
    {
        // Arrange
        var phone = "+919829012345";
        var phoneHash = "hash1";
        _phoneCrypto.Hash(phone).Returns(phoneHash);
        _otpRepo.CountSendsInWindowAsync(phoneHash, Arg.Any<DateTimeOffset>(), Arg.Any<CancellationToken>())
            .Returns(0);
        _otpRepo.CountSendsTodayAsync(phoneHash, Arg.Any<DateTimeOffset>(), Arg.Any<CancellationToken>())
            .Returns(0);

        var handler = CreateHandler();

        // Act
        var result = await handler.Handle(new RequestOtpCommand(phone), CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        await _otpRepo.Received(1).AddAsync(Arg.Is<OtpRecord>(r => r.PhoneHash == phoneHash), Arg.Any<CancellationToken>());
        await _otpRepo.Received(1).AddSendLogAsync(Arg.Is<OtpSendLog>(l => l.PhoneHash == phoneHash), Arg.Any<CancellationToken>());
        await _sms.Received(1).SendOtpAsync(phone, Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    // IDN-T03: 4th OTP request within 15 min → 429 COMMON_RATE_LIMITED
    [Fact]
    public async Task IDN_T03_FourthOtpRequest_Within15Min_ThrowsRateLimitConflict()
    {
        // Arrange
        var phone = "+919829099901";
        var phoneHash = "hash2";
        _phoneCrypto.Hash(phone).Returns(phoneHash);
        _otpRepo.CountSendsInWindowAsync(phoneHash, Arg.Any<DateTimeOffset>(), Arg.Any<CancellationToken>())
            .Returns(3); // already 3 sends in window

        var handler = CreateHandler();

        // Act
        var act = async () => await handler.Handle(new RequestOtpCommand(phone), CancellationToken.None);

        // Assert
        var ex = await act.Should().ThrowAsync<ConflictException>();
        ex.Which.Code.Should().Be("COMMON_RATE_LIMITED");
    }

    // IDN-R03: 10th OTP per day (daily limit)
    [Fact]
    public async Task IDN_R03_DailyLimitReached_ThrowsRateLimitConflict()
    {
        var phone = "+919829099902";
        var phoneHash = "hash3";
        _phoneCrypto.Hash(phone).Returns(phoneHash);
        _otpRepo.CountSendsInWindowAsync(phoneHash, Arg.Any<DateTimeOffset>(), Arg.Any<CancellationToken>())
            .Returns(0); // within window limit
        _otpRepo.CountSendsTodayAsync(phoneHash, Arg.Any<DateTimeOffset>(), Arg.Any<CancellationToken>())
            .Returns(10); // daily limit hit

        var handler = CreateHandler();

        var act = async () => await handler.Handle(new RequestOtpCommand(phone), CancellationToken.None);

        var ex = await act.Should().ThrowAsync<ConflictException>();
        ex.Which.Code.Should().Be("COMMON_RATE_LIMITED");
    }

    // IDN-R02: OTP sent to SMS service is exactly 6 digits
    [Fact]
    public async Task IDN_R02_OtpSentToSms_IsExactly6Digits()
    {
        var phone = "+919829012345";
        _phoneCrypto.Hash(phone).Returns("hash4");
        _otpRepo.CountSendsInWindowAsync(Arg.Any<string>(), Arg.Any<DateTimeOffset>(), Arg.Any<CancellationToken>())
            .Returns(0);
        _otpRepo.CountSendsTodayAsync(Arg.Any<string>(), Arg.Any<DateTimeOffset>(), Arg.Any<CancellationToken>())
            .Returns(0);

        string? capturedOtp = null;
        await _sms.SendOtpAsync(Arg.Any<string>(), Arg.Do<string>(otp => capturedOtp = otp), Arg.Any<CancellationToken>());

        var handler = CreateHandler();
        await handler.Handle(new RequestOtpCommand(phone), CancellationToken.None);

        capturedOtp.Should().NotBeNull().And.MatchRegex(@"^\d{6}$");
    }
}
