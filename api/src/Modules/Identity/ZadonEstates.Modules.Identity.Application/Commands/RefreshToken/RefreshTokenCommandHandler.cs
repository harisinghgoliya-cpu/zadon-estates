using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Logging;
using ZadonEstates.Modules.Identity.Application.Abstractions;
using ZadonEstates.Shared.Application.CQRS;
using ZadonEstates.Shared.Application.Exceptions;
using DomainRefreshToken = ZadonEstates.Modules.Identity.Domain.Entities.RefreshToken;

namespace ZadonEstates.Modules.Identity.Application.Commands.RefreshToken;

// GEN-SEC-03: rotating refresh tokens; IDN-T08: reuse of revoked token → all device sessions revoked
internal sealed partial class RefreshTokenCommandHandler(
    IUserRepository userRepo,
    IJwtTokenService jwt,
    TimeProvider time,
    ILogger<RefreshTokenCommandHandler> logger)
    : ICommandHandler<RefreshTokenCommand, RefreshTokenResult>
{
    // CA1848: pre-compiled log delegates
    [LoggerMessage(Level = LogLevel.Warning, Message = "Refresh token not found — possible reuse attack. Module=Identity Operation=RefreshToken Outcome=NotFound")]
    private static partial void LogTokenNotFound(ILogger logger);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Revoked refresh token reused. Revoking all device sessions. Module=Identity Operation=RefreshToken Outcome=ReuseDetected UserId={UserId}")]
    private static partial void LogTokenReuseDetected(ILogger logger, Guid userId);

    [LoggerMessage(Level = LogLevel.Information, Message = "Refresh token rotated. Module=Identity Operation=RefreshToken Outcome=Rotated UserId={UserId}")]
    private static partial void LogTokenRotated(ILogger logger, Guid userId);

    public async Task<RefreshTokenResult> Handle(RefreshTokenCommand request, CancellationToken ct)
    {
        var now = time.GetUtcNow();
        var tokenHash = HashToken(request.RefreshToken);

        var stored = await userRepo.FindRefreshTokenByHashAsync(tokenHash, ct);

        if (stored is null)
        {
            LogTokenNotFound(logger);
            throw new DomainValidationException("GEN_SEC_03_TOKEN_INVALID", "Refresh token is invalid.");
        }

        if (stored.IsRevoked)
        {
            // IDN-T08: revoked token reused → revoke all sessions on this device
            LogTokenReuseDetected(logger, stored.UserId);
            await userRepo.RevokeAllTokensForDeviceAsync(stored.UserId, stored.DeviceId, ct);
            throw new DomainValidationException("GEN_SEC_03_TOKEN_REUSED", "Refresh token was already used. All sessions on this device have been revoked.");
        }

        if (!stored.IsValid(now))
        {
            throw new DomainValidationException("GEN_SEC_03_TOKEN_EXPIRED", "Refresh token has expired. Please sign in again.");
        }

        var user = await userRepo.FindByIdAsync(stored.UserId, ct)
            ?? throw new NotFoundException("User not found.");

        if (!user.CanSignIn())
        {
            throw new ForbiddenException("Account is suspended.");
        }

        // Rotate: revoke old token, issue new one
        stored.Revoke(now);

        var accessToken = jwt.GenerateAccessToken(user.Id, ["Buyer"], user.HomeCityId);
        var (newTokenRaw, newTokenHash) = jwt.GenerateRefreshToken();
        var newRt = DomainRefreshToken.Create(user.Id, newTokenHash, stored.DeviceId, stored.DeviceName, now);
        await userRepo.AddRefreshTokenAsync(newRt, ct);

        LogTokenRotated(logger, user.Id);

        return new RefreshTokenResult(
            AccessToken: accessToken,
            RefreshToken: newTokenRaw,
            ExpiresAt: now.AddMinutes(15),
            UserId: user.Id);
    }

    private static string HashToken(string token)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(token));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}
