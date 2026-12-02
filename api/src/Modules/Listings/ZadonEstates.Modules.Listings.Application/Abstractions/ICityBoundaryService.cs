namespace ZadonEstates.Modules.Listings.Application.Abstractions;

/// <summary>
/// Checks whether a geo-coordinate lies within the boundary of a city.
/// GEN-VAL-04: boundary is defined as a configurable radius around the city centre
/// for now; PostGIS polygon replaces this in Sprint 9+.
/// </summary>
public interface ICityBoundaryService
{
    /// <summary>
    /// Returns <see langword="true"/> if the coordinate is within the city boundary.
    /// Returns <see langword="false"/> if the city is not found or the coordinate is outside bounds.
    /// </summary>
    Task<bool> IsWithinBoundsAsync(Guid cityId, double lat, double lng, CancellationToken ct = default);
}
