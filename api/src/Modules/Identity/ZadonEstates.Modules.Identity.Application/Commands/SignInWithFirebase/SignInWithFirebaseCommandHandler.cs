using Microsoft.Extensions.Logging;
using ZadonEstates.Modules.Identity.Application.Abstractions;
using ZadonEstates.Modules.Identity.Domain.Entities;
using ZadonEstates.Shared.Application.Audit;
using ZadonEstates.Shared.Application.CQRS;
using ZadonEstates.Shared.Application.Exceptions;
using DomainRefreshToken = ZadonEstates.Modules.Identity.Domain.Entities.RefreshToken;

namespace ZadonEstates.Modules.Identity.Application.Commands.SignInWithFirebase;

// IDN-R01 (revised), IDN-R04, IDN-R10, IDN-R12, IDN-R14, GEN-SEC-03, AUD-01, AUD-06
// Firebase handles OTP delivery + verification on the client (replaces IDN-R02/R03 on the server).
// Backend verifies the Firebase ID token, finds-or-creates the User, and issues our own app session.
internal sealed partial class SignInWithFirebaseCommandHandler(
    IFirebaseTokenVerifier firebaseVerifier,
    IPhoneCryptoService phoneCrypto,
    IUserRepository userRepo,
    IJwtTokenService jwt,
    IIdentityUnitOfWork uow,
    IAuditWriter auditWriter,
    TimeProvider time,
    ILogger<SignInWithFirebaseCommandHandler> logger)
    : ICommandHandler<SignInWithFirebaseCommand, SignInWithFirebaseResult>
{
    // IDN-R10: max active devices
    private const int MaxDevices = 5;

    // CA1848: pre-compiled log delegates (LOG-04: outcome/IDs only — never phone/token/UID)
    [LoggerMessage(Level = LogLevel.Warning, Message = "Firebase sign-in attempt by suspended user. Module=Identity Operation=SignInWithFirebase Outcome=Forbidden UserId={UserId}")]
    private static partial void LogSuspendedSignIn(ILogger logger, Guid userId);

    [LoggerMessage(Level = LogLevel.Information, Message = "Firebase sign-in complete. Module=Identity Operation=SignInWithFirebase Outcome={Outcome} UserId={UserId} IsNewUser={IsNewUser}")]
    private static partial void LogSignInComplete(ILogger logger, string outcome, Guid userId, bool isNewUser);

    public async Task<SignInWithFirebaseResult> Handle(SignInWithFirebaseCommand request, CancellationToken ct)
    {
        var now = time.GetUtcNow();

        // IDN-R14: verify signature, audience (project id) and expiry before trusting phone_number.
        var verified = await firebaseVerifier.VerifyAsync(request.FirebaseIdToken, ct);

        // IDN-R04: phone belongs to exactly one account — find or create by deterministic hash.
        var phoneHash = phoneCrypto.Hash(verified.PhoneE164);
        var user = await userRepo.FindByPhoneHashAsync(phoneHash, ct);
        var isNewUser = user is null;

        if (isNewUser)
        {
            var phoneEncrypted = phoneCrypto.Encrypt(verified.PhoneE164);
            user = User.Register(
                phoneEncrypted: phoneEncrypted,
                phoneHash: phoneHash,
                name: "User",                                    // placeholder — set via UpdateProfile
                preferredLanguage: request.PreferredLanguage ?? "hi",
                homeCityId: Guid.Empty,
                consentVersion: string.Empty,                    // FOLLOW-UP: consent capture on Firebase path (see rule-change doc)
                now: now);
            await userRepo.AddAsync(user, ct);
        }
        else
        {
            // IDN-R12: suspended/non-active users cannot sign in
            if (!user!.CanSignIn())
            {
                LogSuspendedSignIn(logger, user.Id);
                throw new ForbiddenException("Account is not active.");
            }
        }

        user!.RecordSignIn(now);

        // IDN-R10: max 5 active devices — revoke oldest when limit reached.
        var activeCount = await userRepo.CountActiveRefreshTokensAsync(user.Id, ct);
        if (activeCount >= MaxDevices)
        {
            var oldest = await userRepo.GetOldestActiveRefreshTokenAsync(user.Id, ct);
            oldest?.Revoke(now);
        }

        // GEN-SEC-03: access token (15 min) + rotating refresh token (30 days, stored hashed).
        // Mirrors VerifyOtpCommandHandler exactly. Firebase UID is used only as the device id
        // (per-UID device); it is never logged (LOG-04).
        var accessToken = jwt.GenerateAccessToken(user.Id, ["Buyer"], user.HomeCityId);
        var (refreshTokenRaw, refreshTokenHash) = jwt.GenerateRefreshToken();
        var rt = DomainRefreshToken.Create(user.Id, refreshTokenHash, verified.FirebaseUid, "Firebase", now);
        await userRepo.AddRefreshTokenAsync(rt, ct);

        // AUD-01: audit event in the same transaction as the data change (no phone/UID — IDs only).
        await auditWriter.WriteAsync(new AuditEvent(
            EventName: "identity.signed_in_firebase",
            Module: "Identity",
            EntityId: user.Id,
            EntityType: "User",
            ActorId: user.Id,
            CityId: user.HomeCityId == Guid.Empty ? null : user.HomeCityId,
            Reason: null,
            ChangedFields: new Dictionary<string, ChangedField>
            {
                ["isNewUser"] = new ChangedField(null, isNewUser ? "true" : "false"),
            }
        ), ct);

        // AUD-06: flush audit + identity rows in one transaction.
        await uow.SaveChangesAsync(ct);

        var status = user.Status.ToString();
        var outcome = isNewUser ? "USER_REGISTERED" : "USER_SIGNED_IN";
        LogSignInComplete(logger, outcome, user.Id, isNewUser);

        return new SignInWithFirebaseResult(
            AccessToken: accessToken,
            RefreshToken: refreshTokenRaw,
            UserId: user.Id,
            IsNewUser: isNewUser,
            Status: status);
    }
}
