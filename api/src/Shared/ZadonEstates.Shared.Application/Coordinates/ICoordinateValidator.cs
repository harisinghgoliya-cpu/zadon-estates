namespace ZadonEstates.Shared.Application.Coordinates;

/// <summary>
/// Validates whether a geo-coordinate lies within an acceptable distance of a city centre.
/// GEN-VAL-04: PostGIS polygon validation is Sprint 9+; this interface is the stable seam.
/// </summary>
public interface ICoordinateValidator
{
    /// <summary>
    /// Returns <see langword="true"/> if (<paramref name="lat"/>, <paramref name="lng"/>) is within
    /// <paramref name="allowedRadiusKm"/> kilometres of (<paramref name="cityLat"/>, <paramref name="cityLng"/>).
    /// </summary>
    bool IsWithinCity(double lat, double lng, double cityLat, double cityLng, double allowedRadiusKm);
}
