namespace ZadonEstates.Modules.Identity.Application.Abstractions;

// IDN-R14: backend MUST verify the Firebase ID token's signature, audience (project id)
// and expiry before trusting the phone_number claim.
public interface IFirebaseTokenVerifier
{
    // Verifies signature, audience (project id), expiry. Returns the verified phone (E.164) or throws.
    Task<FirebaseVerifiedUser> VerifyAsync(string firebaseIdToken, CancellationToken ct = default);
}

public sealed record FirebaseVerifiedUser(string PhoneE164, string FirebaseUid);
