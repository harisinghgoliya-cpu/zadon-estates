using ZadonEstates.Shared.Domain.Entities;

namespace ZadonEstates.Modules.Search.Domain.Entities;

/// <summary>Placeholder: denormalised search index entry for a listing.</summary>
public class SearchIndex : BaseCityEntity
{
    public Guid ListingId { get; private set; }
    public string IndexedJson { get; private set; } = default!;
    public DateTimeOffset IndexedAt { get; private set; }

    private SearchIndex() { }
}
