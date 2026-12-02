using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Logging;
using ZadonEstates.Modules.Identity.Application.Abstractions;
using ZadonEstates.Modules.Identity.Domain.Entities;
using ZadonEstates.Shared.Application.Audit;
using ZadonEstates.Shared.Application.CQRS;
using ZadonEstates.Shared.Application.Exceptions;
using DomainRefreshToken = ZadonEstates.Modules.Identity.Domain.Entities.RefreshToken;

namespace ZadonEstates.Modules.Identity.Application.Commands.VerifyOtp;

// IDN-R01, IDN-R02, IDN-R03, IDN-R04, IDN-R10, IDN-R11, IDN-R12, GEN-SEC-03
internal sealed partial class VerifyOtpCommandHandler(
    IPhoneCryptoService phoneCrypto,
    IOtpRepository otpRepo,
    IUserRepository userRepo,
    IJwtTokenService jwt,
    IIdentityUnitOfWork uow,
    IAuditWriter auditWriter,
    TimeProvider time,
    ILogger<VerifyOtpCommandHandler> logger)
    : ICommandHandler<VerifyOtpCommand, VerifyOtpResult>
{
    // IDN-R10: max active devices
    private const int MaxDevices = 5;

    // CA1848: pre-compiled log delegates (LOG-07: outcome only, never PII / LOG-04)
    [LoggerMessage(Level = LogLevel.Warning, Message = "OTP verify attempted on locked record. Module=Identity Operation=VerifyOtp Outcome=Locked")]
    private static partial void LogOtpLocked(ILogger logger);

    [LoggerMessage(Level = LogLevel.Warning, Message = "OTP lockout triggered after 5 failed attempts. Module=Identity Operation=VerifyOtp Outcome=NowLocked")]
    private static partial void LogOtpNowLocked(ILogger logger);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Sign-in attempt by suspended user. Module=Identity Operation=VerifyOtp Outcome=Forbidden UserId={UserId}")]
    private static partial void LogSuspendedSignIn(ILogger logger, Guid userId);

    [LoggerMessage(Level = LogLevel.Information, Message = "Sign-in complete. Module=Identity Operation=VerifyOtp Outcome={Outcome} UserId={UserId} IsNewUser={IsNewUser}")]
    private static partial void LogSignInComplete(ILogger logger, string outcome, Guid userId, bool isNewUser);

    public async Task<VerifyOtpResult> Handle(VerifyOtpCommand request, CancellationToken ct)
    {
        var now = time.GetUtcNow();
        var phoneHash = phoneCrypto.Hash(request.Phone);

        var record = await otpRepo.FindActiveByPhoneHashAsync(phoneHash, ct)
            ?? throw new DomainValidationException("IDN_OTP_INVALID", "OTP is invalid or has already been used.");

        // IDN-R03: check lock first
        if (record.IsLocked(now))
        {
            // IDN-T07: warning log must NOT include phone number
            LogOtpLocked(logger);
            throw new ConflictException("IDN_OTP_LOCKED", "Too many wrong attempts. Try again in 30 minutes.");
        }

        // IDN-R02: check expiry
        if (record.IsExpired(now))
        {
            throw new DomainValidationException("IDN_OTP_EXPIRED", "OTP has expired. Request a new one.");
        }

        // IDN-R02: verify OTP hash
        var otpHash = HashOtp(request.Otp);
        if (!string.Equals(record.OtpHash, otpHash, StringComparison.OrdinalIgnoreCase))
        {
            var locked = record.RecordFailedAttempt(now);
            if (locked)
            {
                // IDN-T07: warning log must NOT contain phone
                LogOtpNowLocked(logger);
                throw new ConflictException("IDN_OTP_LOCKED", "Too many wrong attempts. Try again in 30 minutes.");
            }

            throw new DomainValidationException("IDN_OTP_INVALID", "Incorrect OTP.");
        }

        // IDN-R02: single use — mark used
        record.MarkUsed(now);

        // IDN-R04: phone belongs to exactly one account — find or create
        var user = await userRepo.FindByPhoneHashAsync(phoneHash, ct);
        var isNewUser = user is null;

        if (isNewUser)
        {
            var phoneEncrypted = phoneCrypto.Encrypt(request.Phone);
            user = User.Register(
                phoneEncrypted: phoneEncrypted,
                phoneHash: phoneHash,
                name: "User",                   // placeholder — updated via UpdateProfile
                preferredLanguage: "hi",
                homeCityId: Guid.Empty,
                consentVersion: request.ConsentVersion, // IDN-R11
                now: now);
            await userRepo.AddAsync(user, ct);
        }
        else
        {
            // IDN-R12: suspended users cannot sign in
            if (!user!.CanSignIn())
            {
                LogSuspendedSignIn(logger, user.Id);
                throw new ForbiddenException("Account is suspended.");
            }
        }

        user!.RecordSignIn(now);

        // IDN-R10: max 5 active devices — revoke oldest when limit reached
        var activeCount = await userRepo.CountActiveRefreshTokensAsync(user.Id, ct);
        if (activeCount >= MaxDevices)
        {
            var oldest = await userRepo.GetOldestActiveRefreshTokenAsync(user.Id, ct);
            oldest?.Revoke(now);
        }

        // GEN-SEC-03: generate access token (15 min) + refresh token (30 days, stored hashed)
        var accessToken = jwt.GenerateAccessToken(user.Id, ["Buyer"], user.HomeCityId);
        var (refreshTokenRaw, refreshTokenHash) = jwt.GenerateRefreshToken();
        var rt = DomainRefreshToken.Create(user.Id, refreshTokenHash, request.DeviceId, request.DeviceName, now);
        await userRepo.AddRefreshTokenAsync(rt, ct);

        // AUD-01: write audit event in same transaction as the data change
        var eventName = isNewUser ? "USER_REGISTERED" : "USER_SIGNED_IN";
        await auditWriter.WriteAsync(new AuditEvent(
            EventName: eventName,
            Module: "Identity",
            EntityId: user.Id,
            EntityType: "User",
            ActorId: user.Id,
            CityId: user.HomeCityId == Guid.Empty ? null : user.HomeCityId,
            Reason: null
        ), ct);

        // Flush audit row (identity rows were already saved inside repo calls above)
        await uow.SaveChangesAsync(ct);

        var outcome = isNewUser ? "USER_REGISTERED" : "USER_SIGNED_IN";
        LogSignInComplete(logger, outcome, user.Id, isNewUser);

        return new VerifyOtpResult(
            AccessToken: accessToken,
            RefreshToken: refreshTokenRaw,
            ExpiresAt: now.AddMinutes(15), // GEN-SEC-03
            IsNewUser: isNewUser,
            UserId: user.Id);
    }

    internal static string HashOtp(string otp)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(otp));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}
