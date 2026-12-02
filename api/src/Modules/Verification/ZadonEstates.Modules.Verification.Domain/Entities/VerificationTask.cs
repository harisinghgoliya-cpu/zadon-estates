using ZadonEstates.Shared.Domain.Entities;

namespace ZadonEstates.Modules.Verification.Domain.Entities;

public class VerificationTask : BaseCityEntity
{
    public Guid SubjectId { get; private set; }
    public string SubjectType { get; private set; } = default!;
    public VerificationLevel Level { get; private set; } = VerificationLevel.L0;

    private VerificationTask() { }
}

public enum VerificationLevel { L0, L1, L2, L3, L4 }
