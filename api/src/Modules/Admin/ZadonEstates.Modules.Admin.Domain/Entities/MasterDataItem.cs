using ZadonEstates.Shared.Domain.Entities;

namespace ZadonEstates.Modules.Admin.Domain.Entities;

/// <summary>Base class for all configurable master-data entities (cities, area units, templates, etc.).</summary>
public abstract class MasterDataItem : BaseEntity
{
    public string Code { get; protected set; } = default!;
    public string DisplayName { get; protected set; } = default!;
    public bool IsActive { get; protected set; } = true;
    public int SortOrder { get; protected set; }
}
