using ZadonEstates.Shared.Application.Coordinates;

namespace ZadonEstates.Shared.Infrastructure.Coordinates;

/// <summary>
/// Haversine-formula implementation of <see cref="ICoordinateValidator"/>.
/// Accurate to &lt;0.5% at city-level distances — sufficient for city boundary validation.
/// Full PostGIS polygon validation is Sprint 9+.
/// </summary>
public sealed class HaversineCoordinateValidator : ICoordinateValidator
{
    // Earth mean radius in kilometres (WGS-84 approximation)
    private const double EarthRadiusKm = 6371.0;

    /// <inheritdoc/>
    public bool IsWithinCity(double lat, double lng, double cityLat, double cityLng, double allowedRadiusKm)
    {
        var dLat = ToRad(lat - cityLat);
        var dLng = ToRad(lng - cityLng);
        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2)
              + Math.Cos(ToRad(cityLat)) * Math.Cos(ToRad(lat))
              * Math.Sin(dLng / 2) * Math.Sin(dLng / 2);
        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        var distanceKm = EarthRadiusKm * c;
        return distanceKm <= allowedRadiusKm;
    }

    private static double ToRad(double deg)
    {
        return deg * Math.PI / 180.0;
    }
}
