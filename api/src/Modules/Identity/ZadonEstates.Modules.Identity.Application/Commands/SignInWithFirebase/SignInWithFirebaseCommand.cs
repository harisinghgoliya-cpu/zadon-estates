using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Identity.Application.Commands.SignInWithFirebase;

// IDN-R01 (revised), IDN-R04, IDN-R12, IDN-R14, GEN-SEC-03
// Firebase Phone Auth: client obtains a Firebase ID token after SMS/OTP;
// backend verifies it and issues our own app session (JWT + refresh token).
public sealed record SignInWithFirebaseCommand(string FirebaseIdToken, string? PreferredLanguage)
    : ICommand<SignInWithFirebaseResult>;

public sealed record SignInWithFirebaseResult(
    string AccessToken, string RefreshToken, Guid UserId, bool IsNewUser, string Status);
