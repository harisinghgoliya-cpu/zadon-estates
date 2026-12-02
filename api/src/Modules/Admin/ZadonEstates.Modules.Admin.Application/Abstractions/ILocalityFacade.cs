namespace ZadonEstates.Modules.Admin.Application.Abstractions;

/// <summary>
/// Facade consumed by the Search module for outbox payload LocalityName resolution.
/// ADM-R06, SRC-R09: resolves locality names from admin master data without cross-module DB access.
/// </summary>
public interface ILocalityFacade
{
    Task<string?> GetLocalityNameAsync(Guid localityId, string lang = "en", CancellationToken ct = default);
    Task<IReadOnlyList<LocalityInfo>> SearchLocalitiesAsync(Guid cityId, string? query, CancellationToken ct = default);
}

public sealed record LocalityInfo(Guid Id, string Name, string NameHi, double Lat, double Lng);
