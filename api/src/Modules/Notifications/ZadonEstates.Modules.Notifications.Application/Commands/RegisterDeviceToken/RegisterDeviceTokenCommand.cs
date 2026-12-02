using ZadonEstates.Shared.Application.CQRS;

namespace ZadonEstates.Modules.Notifications.Application.Commands.RegisterDeviceToken;

/// <summary>
/// Upsert a device push token for the authenticated user.
/// If a row with (UserId, Token) already exists, refreshes LastSeenAt.
/// NTF-R08: token stored as an opaque device identifier — no PII.
/// </summary>
public sealed record RegisterDeviceTokenCommand(Guid UserId, string Token, string Platform) : ICommand;
