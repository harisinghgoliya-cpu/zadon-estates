using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging;
using ZadonEstates.Modules.Identity.Application.Abstractions;
using ZadonEstates.Shared.Application.Exceptions;

namespace ZadonEstates.Modules.Identity.Infrastructure.Services;

// IDN-R14 (Dev provider): local-dev stand-in for real Firebase Phone Auth so E2E can run
// without real Firebase credentials. Accepts tokens of the form "dev:+919XXXXXXXXX".
// NEVER use in production — Firebase:Provider must be "Admin" there.
// LOG-04: logs provider + outcome only; never the phone or the Firebase UID.
internal sealed partial class DevFirebaseTokenVerifier(ILogger<DevFirebaseTokenVerifier> logger)
    : IFirebaseTokenVerifier
{
    private static readonly Regex DevTokenRegex =
        new(@"^dev:(\+91[6-9]\d{9})$", RegexOptions.Compiled);

    // CA1848: pre-compiled log delegate (LOG-04: no phone/UID)
    [LoggerMessage(Level = LogLevel.Information, Message = "Firebase token verified. Module=Identity Operation=VerifyFirebaseToken Provider=DevFirebase Outcome=Accepted")]
    private static partial void LogAccepted(ILogger logger);

    public Task<FirebaseVerifiedUser> VerifyAsync(string firebaseIdToken, CancellationToken ct = default)
    {
        var match = DevTokenRegex.Match(firebaseIdToken ?? string.Empty);
        if (!match.Success)
        {
            throw new UnauthorizedException("IDN_FIREBASE_TOKEN_INVALID", "Firebase ID token is invalid or expired.");
        }

        var phone = match.Groups[1].Value;

        // Deterministic fake UID derived from the phone (never logged — LOG-04).
        var uidBytes = SHA256.HashData(Encoding.UTF8.GetBytes(phone));
        var fakeUid = "dev-" + Convert.ToHexString(uidBytes).ToLowerInvariant()[..24];

        LogAccepted(logger);
        return Task.FromResult(new FirebaseVerifiedUser(phone, fakeUid));
    }
}
