using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;
using NSubstitute;
using ZadonEstates.Modules.Identity.Application.Abstractions;
using ZadonEstates.Modules.Identity.Application.Commands.SignInWithFirebase;
using ZadonEstates.Modules.Identity.Domain.Entities;
using ZadonEstates.Modules.Identity.Infrastructure.Services;
using ZadonEstates.Shared.Application.Audit;
using ZadonEstates.Shared.Application.Exceptions;

namespace ZadonEstates.UnitTests.Modules.Identity;

/// <summary>
/// Unit tests for the Firebase Phone Auth sign-in path.
/// Rules: IDN-R01 (revised), IDN-R04, IDN-R12, IDN-R14, GEN-SEC-03, AUD-01
/// </summary>
public class SignInWithFirebaseTests
{
    private const string Phone = "+919829012345";
    private const string PhoneHash = "phonehash";
    private const string ConsentVersion = "privacy-v1";

    private readonly IFirebaseTokenVerifier _verifier = Substitute.For<IFirebaseTokenVerifier>();
    private readonly IPhoneCryptoService _phoneCrypto = Substitute.For<IPhoneCryptoService>();
    private readonly IUserRepository _userRepo = Substitute.For<IUserRepository>();
    private readonly IJwtTokenService _jwt = Substitute.For<IJwtTokenService>();
    private readonly IIdentityUnitOfWork _uow = Substitute.For<IIdentityUnitOfWork>();
    private readonly IAuditWriter _auditWriter = Substitute.For<IAuditWriter>();
    private readonly FakeTimeProvider _time = new();

    private SignInWithFirebaseCommandHandler CreateHandler()
    {
        return new SignInWithFirebaseCommandHandler(
            _verifier, _phoneCrypto, _userRepo, _jwt, _uow, _auditWriter, _time,
            NullLogger<SignInWithFirebaseCommandHandler>.Instance);
    }

    private static User MakeActiveUser()
    {
        return User.Register("ENC==", PhoneHash, "Test User", "hi", Guid.NewGuid(), ConsentVersion, DateTimeOffset.UtcNow);
    }

    private void WireDefaults()
    {
        _verifier.VerifyAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(new FirebaseVerifiedUser(Phone, "fb-uid-123"));
        _phoneCrypto.Hash(Phone).Returns(PhoneHash);
        _phoneCrypto.Encrypt(Phone).Returns("ENC==");
        _jwt.GenerateAccessToken(Arg.Any<Guid>(), Arg.Any<IEnumerable<string>>(), Arg.Any<Guid>())
            .Returns("access.token.jwt");
        _jwt.GenerateRefreshToken().Returns(("rawrefresh", "refreshhash"));
    }

    // ---- DevFirebaseTokenVerifier (IDN-R14) ----

    // IDN-R14: a valid dev token yields the embedded phone + a deterministic UID
    [Fact]
    public async Task IDN_R14_DevVerifier_ValidDevToken_ReturnsPhone()
    {
        var verifier = new DevFirebaseTokenVerifier(NullLogger<DevFirebaseTokenVerifier>.Instance);

        var result = await verifier.VerifyAsync("dev:+919829012345", CancellationToken.None);

        result.PhoneE164.Should().Be("+919829012345");
        result.FirebaseUid.Should().NotBeNullOrWhiteSpace();
    }

    // IDN-R14: anything not matching the dev token form is rejected
    [Theory]
    [InlineData("not-a-dev-token")]
    [InlineData("dev:+449829012345")]   // non-Indian
    [InlineData("dev:12345")]
    [InlineData("")]
    public async Task IDN_R14_DevVerifier_InvalidToken_Throws(string token)
    {
        var verifier = new DevFirebaseTokenVerifier(NullLogger<DevFirebaseTokenVerifier>.Instance);

        var act = async () => await verifier.VerifyAsync(token, CancellationToken.None);

        var ex = await act.Should().ThrowAsync<UnauthorizedException>();
        ex.Which.Code.Should().Be("IDN_FIREBASE_TOKEN_INVALID");
    }

    // ---- Handler ----

    // IDN-R04: unknown phone → new user created, isNewUser true
    [Fact]
    public async Task IDN_SignInFirebase_NewPhone_CreatesUser_IsNewUserTrue()
    {
        WireDefaults();
        _userRepo.FindByPhoneHashAsync(PhoneHash, Arg.Any<CancellationToken>()).Returns((User?)null);

        var result = await CreateHandler().Handle(
            new SignInWithFirebaseCommand("dev-token", "en"), CancellationToken.None);

        result.IsNewUser.Should().BeTrue();
        await _userRepo.Received(1).AddAsync(Arg.Any<User>(), Arg.Any<CancellationToken>());
    }

    // IDN-R04: known phone → existing user returned, not duplicated
    [Fact]
    public async Task IDN_SignInFirebase_ExistingPhone_ReturnsExistingUser_IsNewUserFalse()
    {
        WireDefaults();
        var existing = MakeActiveUser();
        _userRepo.FindByPhoneHashAsync(PhoneHash, Arg.Any<CancellationToken>()).Returns(existing);
        _userRepo.CountActiveRefreshTokensAsync(existing.Id, Arg.Any<CancellationToken>()).Returns(0);

        var result = await CreateHandler().Handle(
            new SignInWithFirebaseCommand("dev-token", null), CancellationToken.None);

        result.IsNewUser.Should().BeFalse();
        result.UserId.Should().Be(existing.Id);
        await _userRepo.DidNotReceive().AddAsync(Arg.Any<User>(), Arg.Any<CancellationToken>());
    }

    // IDN-R12: suspended user cannot sign in → 403
    [Fact]
    public async Task IDN_SignInFirebase_SuspendedUser_ThrowsForbidden()
    {
        WireDefaults();
        var suspended = MakeActiveUser();
        suspended.Suspend(_time.GetUtcNow());
        _userRepo.FindByPhoneHashAsync(PhoneHash, Arg.Any<CancellationToken>()).Returns(suspended);

        var act = async () => await CreateHandler().Handle(
            new SignInWithFirebaseCommand("dev-token", null), CancellationToken.None);

        await act.Should().ThrowAsync<ForbiddenException>();
    }

    // GEN-SEC-03: handler issues the app access + refresh tokens
    [Fact]
    public async Task IDN_SignInFirebase_IssuesAccessAndRefreshTokens()
    {
        WireDefaults();
        var existing = MakeActiveUser();
        _userRepo.FindByPhoneHashAsync(PhoneHash, Arg.Any<CancellationToken>()).Returns(existing);
        _userRepo.CountActiveRefreshTokensAsync(existing.Id, Arg.Any<CancellationToken>()).Returns(0);

        var result = await CreateHandler().Handle(
            new SignInWithFirebaseCommand("dev-token", null), CancellationToken.None);

        result.AccessToken.Should().Be("access.token.jwt");
        result.RefreshToken.Should().Be("rawrefresh");
        await _userRepo.Received(1).AddRefreshTokenAsync(Arg.Any<RefreshToken>(), Arg.Any<CancellationToken>());
        await _auditWriter.Received(1).WriteAsync(
            Arg.Is<AuditEvent>(e => e.EventName == "identity.signed_in_firebase"),
            Arg.Any<CancellationToken>());
        await _uow.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}

/// <summary>
/// Validator tests for SignInWithFirebaseCommand.
/// Rules: IDN-R05, IDN-R14
/// </summary>
public class SignInWithFirebaseValidatorTests
{
    private readonly SignInWithFirebaseCommandValidator _validator = new();

    // IDN-R14: token is required
    [Fact]
    public void IDN_SignInFirebase_EmptyToken_Fails()
    {
        var result = _validator.Validate(new SignInWithFirebaseCommand("", "hi"));
        result.IsValid.Should().BeFalse();
    }

    // IDN-R05: preferred language, if provided, must be "hi" or "en"
    [Theory]
    [InlineData("fr")]
    [InlineData("xx")]
    [InlineData("")]
    public void IDN_SignInFirebase_InvalidLanguage_Fails(string lang)
    {
        var result = _validator.Validate(new SignInWithFirebaseCommand("some-token", lang));
        result.IsValid.Should().BeFalse();
    }

    [Theory]
    [InlineData("hi")]
    [InlineData("en")]
    [InlineData(null)]
    public void IDN_SignInFirebase_ValidInput_Passes(string? lang)
    {
        var result = _validator.Validate(new SignInWithFirebaseCommand("some-token", lang));
        result.IsValid.Should().BeTrue();
    }
}
