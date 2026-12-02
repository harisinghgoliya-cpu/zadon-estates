namespace ZadonEstates.Modules.Leads.Application.DTOs;

/// <summary>
/// Lead response DTO.
/// LDS-R08: never exposes seller/buyer phone or email — only IDs are returned.
/// </summary>
public sealed record LeadDto(
    Guid Id,
    Guid ListingId,
    string ListingTitle,
    Guid BuyerId,          // No name/phone — LDS-R08
    string Status,
    string? BuyerMessage,
    string? SellerNote,
    DateTimeOffset ExpiresAt,
    DateTimeOffset CreatedAt);
