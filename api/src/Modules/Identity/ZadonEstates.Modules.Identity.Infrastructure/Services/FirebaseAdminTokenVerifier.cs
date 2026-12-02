using FirebaseAdmin;
using FirebaseAdmin.Auth;
using Microsoft.Extensions.Logging;
using ZadonEstates.Modules.Identity.Application.Abstractions;
using ZadonEstates.Shared.Application.Exceptions;
using ZadonEstates.Shared.Domain.Exceptions;

namespace ZadonEstates.Modules.Identity.Infrastructure.Services;

// IDN-R14 (Admin provider): verifies the Firebase ID token's signature, audience (project id)
// and expiry via the Firebase Admin SDK, then reads the verified phone_number claim.
// The FirebaseApp is initialised once from service-account credentials in IdentityModule.
// LOG-04: logs provider + outcome only; never the phone or the Firebase UID.
internal sealed partial class FirebaseAdminTokenVerifier(
    FirebaseApp app,
    ILogger<FirebaseAdminTokenVerifier> logger)
    : IFirebaseTokenVerifier
{
    // CA1848: pre-compiled log delegates (LOG-04: no phone/UID)
    [LoggerMessage(Level = LogLevel.Information, Message = "Firebase token verified. Module=Identity Operation=VerifyFirebaseToken Provider=FirebaseAdmin Outcome=Accepted")]
    private static partial void LogAccepted(ILogger logger);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Firebase token rejected. Module=Identity Operation=VerifyFirebaseToken Provider=FirebaseAdmin Outcome=Rejected")]
    private static partial void LogRejected(ILogger logger);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Firebase token has no phone_number claim. Module=Identity Operation=VerifyFirebaseToken Provider=FirebaseAdmin Outcome=NoPhone")]
    private static partial void LogNoPhone(ILogger logger);

    public async Task<FirebaseVerifiedUser> VerifyAsync(string firebaseIdToken, CancellationToken ct = default)
    {
        FirebaseToken token;
        try
        {
            // Verifies signature, audience (project id of `app`) and expiry (IDN-R14).
            token = await FirebaseAuth.GetAuth(app).VerifyIdTokenAsync(firebaseIdToken, ct);
        }
        catch (FirebaseAuthException)
        {
            // LOG-04: never log the token or any claim value
            LogRejected(logger);
            throw new UnauthorizedException("IDN_FIREBASE_TOKEN_INVALID", "Firebase ID token is invalid or expired.");
        }

        if (!token.Claims.TryGetValue("phone_number", out var phoneClaim)
            || phoneClaim is not string phone
            || string.IsNullOrWhiteSpace(phone))
        {
            LogNoPhone(logger);
            throw new DomainValidationException("IDN_FIREBASE_NO_PHONE", "Firebase token has no verified phone number.");
        }

        LogAccepted(logger);
        return new FirebaseVerifiedUser(phone, token.Uid);
    }
}
