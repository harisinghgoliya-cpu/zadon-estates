using ZadonEstates.Shared.Domain.Entities;

namespace ZadonEstates.Modules.Admin.Domain.Entities;

/// <summary>
/// Locality master data entity. ADM-R05, ADM-R06, ZE-002, SRC-R09.
/// Localities belong to a City and are managed by Admin only.
/// </summary>
public sealed class Locality : BaseEntity
{
    public Guid CityId { get; private set; }
    public string Name { get; private set; } = default!;
    public string NameHi { get; private set; } = default!;
    public bool IsActive { get; private set; } = true;
    public double Latitude { get; private set; }
    public double Longitude { get; private set; }

    private Locality() { }

    /// <summary>Factory method — creates and returns a new Locality. ADM-R05.</summary>
    public static Locality Create(
        Guid cityId,
        string name,
        string nameHi,
        double lat,
        double lng,
        DateTimeOffset now)
    {
        if (cityId == Guid.Empty)
        {
            throw new ArgumentException("CityId must not be empty.", nameof(cityId));
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(nameHi);

        return new Locality
        {
            CityId = cityId,
            Name = name,
            NameHi = nameHi,
            Latitude = lat,
            Longitude = lng,
            IsActive = true,
            CreatedAt = now,
            UpdatedAt = now,
        };
    }
}
