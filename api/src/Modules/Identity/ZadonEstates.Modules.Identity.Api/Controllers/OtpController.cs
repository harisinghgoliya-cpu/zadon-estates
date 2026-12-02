using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ZadonEstates.Modules.Identity.Application.Commands.RefreshToken;
using ZadonEstates.Modules.Identity.Application.Commands.RequestOtp;
using ZadonEstates.Modules.Identity.Application.Commands.SignInWithFirebase;
using ZadonEstates.Modules.Identity.Application.Commands.VerifyOtp;

namespace ZadonEstates.Modules.Identity.Api.Controllers;

/// <summary>
/// Phone OTP sign-in and JWT token lifecycle endpoints.
/// Rules: IDN-R01 to IDN-R04, IDN-R10 to IDN-R12, GEN-SEC-03
/// </summary>
[ApiController]
[Route("api/v1/identity")]
public sealed class OtpController(IMediator mediator) : ControllerBase
{
    /// <summary>
    /// Request a 6-digit OTP for the given Indian mobile number. (IDN-R01, IDN-R03)
    /// </summary>
    /// <remarks>
    /// Rate limits: 3 sends per 15 min, 10 per day (IDN-R03).
    /// Phone must be an E.164 Indian mobile: +91 followed by digit 6–9 and 9 more digits (GEN-VAL-02).
    /// </remarks>
    [HttpPost("otp/request")]
    [AllowAnonymous] // Reason: this IS the first step of authentication — no token exists yet
    [ProducesResponseType(typeof(RequestOtpResult), 200)]
    [ProducesResponseType(400)]  // COMMON_VALIDATION_FAILED
    [ProducesResponseType(429)]  // COMMON_RATE_LIMITED (IDN-R03)
    public async Task<IActionResult> RequestOtpAsync(
        [FromBody] RequestOtpCommand command,
        CancellationToken ct)
    {
        var result = await mediator.Send(command, ct);
        return Ok(result);
    }

    /// <summary>
    /// Verify OTP and issue JWT access + refresh tokens. (IDN-R01, IDN-R02, IDN-R10, IDN-R11, IDN-R12)
    /// </summary>
    [HttpPost("otp/verify")]
    [AllowAnonymous] // Reason: this IS the authentication endpoint that produces the tokens
    [ProducesResponseType(typeof(VerifyOtpResult), 200)]
    [ProducesResponseType(400)]   // COMMON_VALIDATION_FAILED
    [ProducesResponseType(403)]   // IDN-R12: suspended user
    [ProducesResponseType(422)]   // IDN_OTP_INVALID / IDN_OTP_EXPIRED
    [ProducesResponseType(429)]   // IDN_OTP_LOCKED (IDN-R03)
    public async Task<IActionResult> VerifyOtpAsync(
        [FromBody] VerifyOtpCommand command,
        CancellationToken ct)
    {
        var result = await mediator.Send(command, ct);
        return Ok(result);
    }

    /// <summary>
    /// Sign in with a Firebase Phone Auth ID token. (IDN-R01 revised, IDN-R04, IDN-R12, IDN-R14, GEN-SEC-03)
    /// </summary>
    /// <remarks>
    /// Firebase delivers + verifies the SMS OTP on the client. The client sends the resulting Firebase
    /// ID token here; the backend verifies it (signature, audience/project id, expiry — IDN-R14),
    /// finds-or-creates the user, and issues our own app access + refresh tokens.
    /// </remarks>
    [HttpPost("auth/firebase")]
    [AllowAnonymous] // Reason: public sign-in endpoint — the Firebase ID token IS the credential
    [ProducesResponseType(typeof(SignInWithFirebaseResponse), 200)]
    [ProducesResponseType(400)]   // COMMON_VALIDATION_FAILED
    [ProducesResponseType(401)]   // IDN_FIREBASE_TOKEN_INVALID (IDN-R14)
    [ProducesResponseType(403)]   // IDN-R12: user not active
    [ProducesResponseType(422)]   // IDN_FIREBASE_NO_PHONE
    public async Task<IActionResult> SignInWithFirebaseAsync(
        [FromBody] SignInWithFirebaseRequest req,
        CancellationToken ct)
    {
        var result = await mediator.Send(
            new SignInWithFirebaseCommand(req.FirebaseIdToken, req.PreferredLanguage), ct);

        return Ok(new SignInWithFirebaseResponse(
            result.AccessToken, result.RefreshToken, result.UserId, result.IsNewUser, result.Status));
    }

    /// <summary>
    /// Rotate JWT refresh token and issue new access + refresh token pair. (GEN-SEC-03)
    /// </summary>
    /// <remarks>
    /// Reusing a revoked refresh token revokes ALL sessions for that device (IDN-T08).
    /// </remarks>
    [HttpPost("token/refresh")]
    [AllowAnonymous] // Reason: caller may not have a valid access token — this is how they get one
    [ProducesResponseType(typeof(RefreshTokenResult), 200)]
    [ProducesResponseType(400)]   // COMMON_VALIDATION_FAILED
    [ProducesResponseType(422)]   // GEN_SEC_03_TOKEN_REUSED / EXPIRED
    public async Task<IActionResult> RefreshTokenAsync(
        [FromBody] RefreshTokenCommand command,
        CancellationToken ct)
    {
        var result = await mediator.Send(command, ct);
        return Ok(result);
    }
}

// GEN-API: camelCase JSON request/response for the Firebase sign-in endpoint.
public sealed record SignInWithFirebaseRequest(string FirebaseIdToken, string? PreferredLanguage);

public sealed record SignInWithFirebaseResponse(
    string AccessToken, string RefreshToken, Guid UserId, bool IsNewUser, string Status);
