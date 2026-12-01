using ZadonEstates.Shared.Domain.Entities;

namespace ZadonEstates.Modules.Identity.Domain.Entities;

public class User : BaseEntity
{
    public string Phone { get; private set; } = default!;
    public string? Email { get; private set; }
    public string Name { get; private set; } = default!;
    public string PreferredLanguage { get; private set; } = "hi";
    public Guid HomeCityId { get; private set; }
    public UserStatus Status { get; private set; } = UserStatus.Active;

    private User() { }

    public static User Register(string phone, string name, string preferredLanguage, Guid homeCityId)
    {
        return new User
        {
            Phone = phone,
            Name = name,
            PreferredLanguage = preferredLanguage,
            HomeCityId = homeCityId,
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow
        };
    }
}

public enum UserStatus { Active, Suspended, PendingDeletion, Deleted }
