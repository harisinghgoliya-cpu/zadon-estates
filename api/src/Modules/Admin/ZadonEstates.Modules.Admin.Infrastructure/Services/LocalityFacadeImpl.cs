using Microsoft.EntityFrameworkCore;
using ZadonEstates.Modules.Admin.Application.Abstractions;
using ZadonEstates.Modules.Admin.Infrastructure.Persistence;

namespace ZadonEstates.Modules.Admin.Infrastructure.Services;

/// <summary>
/// Implements ILocalityFacade. ADM-R06, SRC-R09.
/// Resolves locality names from admin.localities for outbox payload hydration
/// and search suggest — without exposing AdminDbContext outside this module.
/// </summary>
internal sealed class LocalityFacadeImpl(AdminDbContext db) : ILocalityFacade
{
    public async Task<string?> GetLocalityNameAsync(Guid localityId, string lang = "en", CancellationToken ct = default)
    {
        var loc = await db.Localities
            .Where(l => l.Id == localityId && l.IsActive && !l.IsDeleted)
            .Select(l => new { l.Name, l.NameHi })
            .FirstOrDefaultAsync(ct);

        return loc is null ? null : (lang == "hi" ? loc.NameHi : loc.Name);
    }

    public async Task<IReadOnlyList<LocalityInfo>> SearchLocalitiesAsync(Guid cityId, string? query, CancellationToken ct = default)
    {
        var all = await db.Localities
            .Where(l => l.CityId == cityId && l.IsActive && !l.IsDeleted)
            .OrderBy(l => l.Name)
            .Select(l => new LocalityInfo(l.Id, l.Name, l.NameHi, l.Latitude, l.Longitude))
            .ToListAsync(ct);

        return string.IsNullOrWhiteSpace(query)
            ? all
            : all
                .Where(l =>
                    l.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                    l.NameHi.Contains(query, StringComparison.Ordinal))
                .ToList();
    }
}
