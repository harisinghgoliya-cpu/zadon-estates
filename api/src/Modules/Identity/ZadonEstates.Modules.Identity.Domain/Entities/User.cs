using ZadonEstates.Shared.Domain.Entities;
using ZadonEstates.Shared.Domain.Exceptions;

namespace ZadonEstates.Modules.Identity.Domain.Entities;

// IDN-R01, IDN-R04, IDN-R05, IDN-R10, IDN-R11, IDN-R12, IDN-R13
public sealed class User : BaseEntity
{
    // GEN-SEC-05: phone encrypted at column level — stored as encrypted value
    public string PhoneEncrypted { get; private set; } = default!;

    // SHA-256 of phone for deterministic lookup (never logged — LOG-04)
    public string PhoneHash { get; private set; } = default!;

    public string? Email { get; private set; }
    public bool IsEmailVerified { get; private set; }

    // IDN-R05: name 2–60 chars, letters/spaces/./'  (validation in command validator)
    public string Name { get; private set; } = default!;

    // IDN-R05: hi or en
    public string PreferredLanguage { get; private set; } = "hi";

    public Guid HomeCityId { get; private set; }

    // GEN-VAL-07: stored as string
    public UserStatus Status { get; private set; } = UserStatus.Active;

    public DateTimeOffset? LastSignedInAt { get; private set; }

    // IDN-R11: consent recorded at sign-up
    public string? ConsentVersion { get; private set; }
    public DateTimeOffset? ConsentGivenAt { get; private set; }

    private User() { }

    // Factory — called after first successful OTP verify
    public static User Register(
        string phoneEncrypted,
        string phoneHash,
        string name,
        string preferredLanguage,
        Guid homeCityId,
        string consentVersion,
        DateTimeOffset now)
    {
        return new User
        {
            PhoneEncrypted = phoneEncrypted,
            PhoneHash = phoneHash,
            Name = name,
            PreferredLanguage = preferredLanguage,
            HomeCityId = homeCityId,
            Status = UserStatus.Active,
            ConsentVersion = consentVersion,
            ConsentGivenAt = now,
            CreatedAt = now,
            UpdatedAt = now,
        };
    }

    // IDN-R12: only Active users can sign in; IDN-R13: Suspended users are also blocked
    public bool CanSignIn()
    {
        return Status == UserStatus.Active;
    }

    public void RecordSignIn(DateTimeOffset now)
    {
        LastSignedInAt = now;
        UpdatedAt = now;
    }

    // IDN-R05: profile update
    public void UpdateProfile(string name, string preferredLanguage, Guid homeCityId, DateTimeOffset now)
    {
        Name = name;
        PreferredLanguage = preferredLanguage;
        HomeCityId = homeCityId;
        UpdatedAt = now;
    }

    // IDN-R13: admin suspend action
    public void Suspend(DateTimeOffset now)
    {
        if (Status == UserStatus.Deleted)
        {
            throw new DomainValidationException("IDN_CANNOT_SUSPEND_DELETED", "Cannot suspend a deleted user.");
        }

        Status = UserStatus.Suspended;
        UpdatedAt = now;
    }
}

public enum UserStatus { Active, Suspended, PendingDeletion, Deleted }
