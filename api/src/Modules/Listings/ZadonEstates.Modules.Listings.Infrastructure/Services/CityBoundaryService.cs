using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ZadonEstates.Modules.Listings.Application.Abstractions;
using ZadonEstates.Modules.Listings.Infrastructure.Persistence;
using ZadonEstates.Shared.Application.Coordinates;

namespace ZadonEstates.Modules.Listings.Infrastructure.Services;

/// <summary>
/// Validates listing coordinates against the city centre radius.
/// GEN-ARC-08: radius is read from config key "Listings:CityBoundaryRadiusKm" (default 50 km).
/// Full PostGIS polygon boundary is Sprint 9+.
/// </summary>
internal sealed partial class CityBoundaryService(
    CityReadDbContext cityDb,
    ICoordinateValidator validator,
    IConfiguration config,
    ILogger<CityBoundaryService> logger) : ICityBoundaryService
{
    [LoggerMessage(Level = LogLevel.Warning, Message = "City not found for boundary check. Module=Listings Operation=ValidateCoordinates CityId={CityId}")]
    private static partial void LogCityNotFound(ILogger logger, Guid cityId);

    public async Task<bool> IsWithinBoundsAsync(Guid cityId, double lat, double lng, CancellationToken ct = default)
    {
        // GEN-ARC-08: no hard-coded limits — radius comes from config
        var radiusKm = config.GetValue<double>("Listings:CityBoundaryRadiusKm", 50.0);

        var city = await cityDb.Cities.FindAsync([cityId], ct);
        if (city is null)
        {
            // LOG-01: log IDs only, never coordinates (GEN-SEC-01)
            LogCityNotFound(logger, cityId);
            return false;
        }

        return validator.IsWithinCity(lat, lng, city.Latitude, city.Longitude, radiusKm);
    }
}
