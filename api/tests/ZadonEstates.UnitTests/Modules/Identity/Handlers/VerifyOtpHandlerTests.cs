using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;
using NSubstitute;
using ZadonEstates.Modules.Identity.Application.Abstractions;
using ZadonEstates.Modules.Identity.Application.Commands.VerifyOtp;
using ZadonEstates.Modules.Identity.Domain.Entities;
using ZadonEstates.Shared.Application.Audit;
using ZadonEstates.Shared.Application.Exceptions;
using DomainValidationException = ZadonEstates.Shared.Domain.Exceptions.DomainValidationException;

namespace ZadonEstates.UnitTests.Modules.Identity.Handlers;

/// <summary>
/// Unit tests for VerifyOtpCommandHandler.
/// Rules: IDN-R01, IDN-R02, IDN-R03, IDN-R04, IDN-R10, IDN-R11, IDN-R12, GEN-SEC-03
/// Scenarios: IDN-T04, IDN-T05, IDN-T06, IDN-T07, IDN-T09
/// </summary>
public class VerifyOtpHandlerTests
{
    private readonly IPhoneCryptoService _phoneCrypto = Substitute.For<IPhoneCryptoService>();
    private readonly IOtpRepository _otpRepo = Substitute.For<IOtpRepository>();
    private readonly IUserRepository _userRepo = Substitute.For<IUserRepository>();
    private readonly IJwtTokenService _jwt = Substitute.For<IJwtTokenService>();
    private readonly IIdentityUnitOfWork _uow = Substitute.For<IIdentityUnitOfWork>();
    private readonly IAuditWriter _auditWriter = Substitute.For<IAuditWriter>();
    private readonly FakeTimeProvider _time = new();

    private const string Phone = "+919829012345";
    private const string PhoneHash = "phonehash";
    private const string RawOtp = "123456";
    private const string ConsentVersion = "privacy-v1";
    private const string DeviceId = "device-abc";

    private VerifyOtpCommandHandler CreateHandler()
    {
        return new VerifyOtpCommandHandler(
            _phoneCrypto, _otpRepo, _userRepo, _jwt, _uow, _auditWriter, _time,
            NullLogger<VerifyOtpCommandHandler>.Instance);
    }

    private static string ComputeOtpHash(string otp)
    {
        return VerifyOtpCommandHandler_HashOtpHelper.Hash(otp);
    }

    private static OtpRecord MakeActiveRecord(DateTimeOffset now)
    {
        return OtpRecord.Create(PhoneHash, ComputeOtpHash(RawOtp), now);
    }

    private static User MakeActiveUser()
    {
        return User.Register("ENC==", PhoneHash, "Test User", "hi", Guid.NewGuid(), ConsentVersion, DateTimeOffset.UtcNow);
    }

    // IDN-T04: Correct OTP within 5 min → tokens issued
    [Fact]
    public async Task IDN_T04_CorrectOtp_WithinExpiry_ReturnsTokens()
    {
        var now = _time.GetUtcNow();
        var record = MakeActiveRecord(now);
        var user = MakeActiveUser();

        _phoneCrypto.Hash(Phone).Returns(PhoneHash);
        _phoneCrypto.Encrypt(Phone).Returns("ENC==");
        _otpRepo.FindActiveByPhoneHashAsync(PhoneHash, Arg.Any<CancellationToken>()).Returns(record);
        _userRepo.FindByPhoneHashAsync(PhoneHash, Arg.Any<CancellationToken>()).Returns(user);
        _userRepo.CountActiveRefreshTokensAsync(user.Id, Arg.Any<CancellationToken>()).Returns(0);
        _jwt.GenerateAccessToken(Arg.Any<Guid>(), Arg.Any<IEnumerable<string>>(), Arg.Any<Guid>())
            .Returns("access.token.jwt");
        _jwt.GenerateRefreshToken().Returns(("rawrefresh", "refreshhash"));

        var result = await CreateHandler().Handle(
            new VerifyOtpCommand(Phone, RawOtp, DeviceId, null, ConsentVersion),
            CancellationToken.None);

        result.AccessToken.Should().Be("access.token.jwt");
        result.RefreshToken.Should().Be("rawrefresh");
    }

    // IDN-T05: Correct OTP after 5 min → 422 IDN_OTP_EXPIRED
    [Fact]
    public async Task IDN_T05_CorrectOtp_AfterExpiry_ThrowsOtpExpired()
    {
        var now = _time.GetUtcNow();
        var record = MakeActiveRecord(now);

        _phoneCrypto.Hash(Phone).Returns(PhoneHash);
        _otpRepo.FindActiveByPhoneHashAsync(PhoneHash, Arg.Any<CancellationToken>()).Returns(record);

        // Advance clock past 5 min
        _time.Advance(TimeSpan.FromMinutes(6));

        var act = async () => await CreateHandler().Handle(
            new VerifyOtpCommand(Phone, RawOtp, DeviceId, null, ConsentVersion),
            CancellationToken.None);

        var ex = await act.Should().ThrowAsync<DomainValidationException>();
        ex.Which.Code.Should().Be("IDN_OTP_EXPIRED");
    }

    // IDN-T06: Same OTP used twice → second call 422 IDN_OTP_INVALID
    [Fact]
    public async Task IDN_T06_OtpUsedTwice_SecondCall_ThrowsOtpInvalid()
    {
        var now = _time.GetUtcNow();
        var record = MakeActiveRecord(now);
        var user = MakeActiveUser();

        _phoneCrypto.Hash(Phone).Returns(PhoneHash);
        _phoneCrypto.Encrypt(Phone).Returns("ENC==");
        _otpRepo.FindActiveByPhoneHashAsync(PhoneHash, Arg.Any<CancellationToken>()).Returns(record);
        _userRepo.FindByPhoneHashAsync(PhoneHash, Arg.Any<CancellationToken>()).Returns(user);
        _userRepo.CountActiveRefreshTokensAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns(0);
        _jwt.GenerateAccessToken(Arg.Any<Guid>(), Arg.Any<IEnumerable<string>>(), Arg.Any<Guid>())
            .Returns("access.jwt");
        _jwt.GenerateRefreshToken().Returns(("rawref", "refhash"));

        var cmd = new VerifyOtpCommand(Phone, RawOtp, DeviceId, null, ConsentVersion);
        var handler = CreateHandler();

        // First call succeeds, marks OTP used
        await handler.Handle(cmd, CancellationToken.None);

        // After first call, FindActiveByPhoneHashAsync returns null (OTP is used)
        _otpRepo.FindActiveByPhoneHashAsync(PhoneHash, Arg.Any<CancellationToken>())
            .Returns((OtpRecord?)null);

        var act = async () => await handler.Handle(cmd, CancellationToken.None);

        var ex = await act.Should().ThrowAsync<DomainValidationException>();
        ex.Which.Code.Should().Be("IDN_OTP_INVALID");
    }

    // IDN-T07: 5 wrong OTPs → locked 30 min, 429 IDN_OTP_LOCKED
    [Fact]
    public async Task IDN_T07_FiveWrongOtps_ThrowsOtpLocked()
    {
        var now = _time.GetUtcNow();
        var record = OtpRecord.Create(PhoneHash, "correcthash_notmatchingwrong", now);

        _phoneCrypto.Hash(Phone).Returns(PhoneHash);
        _otpRepo.FindActiveByPhoneHashAsync(PhoneHash, Arg.Any<CancellationToken>()).Returns(record);

        var handler = CreateHandler();

        // 4 wrong attempts don't lock
        for (int i = 0; i < 4; i++)
        {
            try
            {
                await handler.Handle(new VerifyOtpCommand(Phone, "000000", DeviceId, null, ConsentVersion), CancellationToken.None);
            }
            catch (DomainValidationException)
            {
                // expected IDN_OTP_INVALID
            }
        }

        // 5th attempt triggers lock
        var act = async () => await handler.Handle(
            new VerifyOtpCommand(Phone, "000000", DeviceId, null, ConsentVersion),
            CancellationToken.None);

        var ex = await act.Should().ThrowAsync<ConflictException>();
        ex.Which.Code.Should().Be("IDN_OTP_LOCKED");
    }

    // IDN-T09: Sign-in on 6th device → oldest session revoked
    [Fact]
    public async Task IDN_T09_SixthDevice_OldestSessionRevoked()
    {
        var now = _time.GetUtcNow();
        var record = MakeActiveRecord(now);
        var user = MakeActiveUser();
        var oldestToken = RefreshToken.Create(user.Id, "oldhash", "old-device", null, now.AddDays(-29));

        _phoneCrypto.Hash(Phone).Returns(PhoneHash);
        _phoneCrypto.Encrypt(Phone).Returns("ENC==");
        _otpRepo.FindActiveByPhoneHashAsync(PhoneHash, Arg.Any<CancellationToken>()).Returns(record);
        _userRepo.FindByPhoneHashAsync(PhoneHash, Arg.Any<CancellationToken>()).Returns(user);
        _userRepo.CountActiveRefreshTokensAsync(user.Id, Arg.Any<CancellationToken>())
            .Returns(5); // already at max devices (IDN-R10)
        _userRepo.GetOldestActiveRefreshTokenAsync(user.Id, Arg.Any<CancellationToken>())
            .Returns(oldestToken);
        _jwt.GenerateAccessToken(Arg.Any<Guid>(), Arg.Any<IEnumerable<string>>(), Arg.Any<Guid>())
            .Returns("access.jwt");
        _jwt.GenerateRefreshToken().Returns(("rawref", "refhash"));

        await CreateHandler().Handle(
            new VerifyOtpCommand(Phone, RawOtp, DeviceId, null, ConsentVersion),
            CancellationToken.None);

        // Oldest token was revoked
        oldestToken.IsRevoked.Should().BeTrue();
    }

    // IDN-R04: Phone belongs to exactly one account — existing user is found, not duplicated
    [Fact]
    public async Task IDN_R04_ExistingUser_IsFoundByPhoneHash_NotDuplicated()
    {
        var now = _time.GetUtcNow();
        var record = MakeActiveRecord(now);
        var existingUser = MakeActiveUser();

        _phoneCrypto.Hash(Phone).Returns(PhoneHash);
        _otpRepo.FindActiveByPhoneHashAsync(PhoneHash, Arg.Any<CancellationToken>()).Returns(record);
        _userRepo.FindByPhoneHashAsync(PhoneHash, Arg.Any<CancellationToken>()).Returns(existingUser);
        _userRepo.CountActiveRefreshTokensAsync(existingUser.Id, Arg.Any<CancellationToken>()).Returns(0);
        _jwt.GenerateAccessToken(Arg.Any<Guid>(), Arg.Any<IEnumerable<string>>(), Arg.Any<Guid>())
            .Returns("access.jwt");
        _jwt.GenerateRefreshToken().Returns(("rawref", "refhash"));

        var result = await CreateHandler().Handle(
            new VerifyOtpCommand(Phone, RawOtp, DeviceId, null, ConsentVersion),
            CancellationToken.None);

        result.IsNewUser.Should().BeFalse();
        await _userRepo.DidNotReceive().AddAsync(Arg.Any<User>(), Arg.Any<CancellationToken>());
    }
}

// Helper: expose internal HashOtp via test-visible wrapper
internal static class VerifyOtpCommandHandler_HashOtpHelper
{
    public static string Hash(string otp)
    {
        var bytes = System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(otp));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}
