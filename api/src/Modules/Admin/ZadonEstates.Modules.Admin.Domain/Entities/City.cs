using ZadonEstates.Shared.Domain.Entities;

namespace ZadonEstates.Modules.Admin.Domain.Entities;

/// <summary>
/// City master data entity. ADM-R05, ZE-002.
/// Cities are managed by Admin only.
/// </summary>
public sealed class City : BaseEntity
{
    public string Name { get; private set; } = default!;
    public string NameHi { get; private set; } = default!;
    public string State { get; private set; } = "Rajasthan";
    public bool IsActive { get; private set; } = true;
    public double Latitude { get; private set; }
    public double Longitude { get; private set; }
    public string PinCodePrefix { get; private set; } = default!; // "332" for Sikar

    private City() { }

    /// <summary>Factory method — creates and returns a new City. ADM-R05.</summary>
    public static City Create(
        string name,
        string nameHi,
        double lat,
        double lng,
        string pinCodePrefix,
        DateTimeOffset now)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(nameHi);
        ArgumentException.ThrowIfNullOrWhiteSpace(pinCodePrefix);

        return new City
        {
            Name = name,
            NameHi = nameHi,
            Latitude = lat,
            Longitude = lng,
            PinCodePrefix = pinCodePrefix,
            IsActive = true,
            CreatedAt = now,
            UpdatedAt = now,
        };
    }
}
