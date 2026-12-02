using Microsoft.EntityFrameworkCore;
using ZadonEstates.Modules.Notifications.Domain.Entities;

namespace ZadonEstates.Modules.Notifications.Infrastructure.Persistence;

/// <summary>
/// EF Core DbContext for the notifications schema.
/// GEN-ARC-03: one schema per module ("notifications").
/// NTF-R03: templates stored in notification_templates table.
/// </summary>
public sealed class NotificationsDbContext(DbContextOptions<NotificationsDbContext> options)
    : DbContext(options)
{
    public DbSet<InAppNotification> InAppNotifications => Set<InAppNotification>();
    public DbSet<NotificationTemplate> NotificationTemplates => Set<NotificationTemplate>();
    public DbSet<DeviceToken> DeviceTokens => Set<DeviceToken>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("notifications"); // GEN-ARC-03

        // ── InAppNotification ──────────────────────────────────────────────────
        modelBuilder.Entity<InAppNotification>(e =>
        {
            e.ToTable("in_app_notifications");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.UserId).HasColumnName("user_id").IsRequired();
            e.HasIndex(x => x.UserId);
            e.Property(x => x.CityId).HasColumnName("city_id");
            e.Property(x => x.EventType).HasColumnName("event_type").HasMaxLength(100).IsRequired();
            e.HasIndex(x => x.EventType);
            e.Property(x => x.TemplateKey).HasColumnName("template_key").HasMaxLength(100).IsRequired();
            // NTF-R08: title/body from templates, no PII
            e.Property(x => x.Title).HasColumnName("title").HasMaxLength(200).IsRequired();
            e.Property(x => x.Body).HasColumnName("body").HasMaxLength(500).IsRequired();
            e.Property(x => x.IsRead).HasColumnName("is_read").IsRequired();
            e.HasIndex(x => new { x.UserId, x.IsRead }); // supports unread count + feed queries
            e.Property(x => x.ReadAt).HasColumnName("read_at");
            // NTF-R05: expiry
            e.Property(x => x.ExpiresAt).HasColumnName("expires_at").IsRequired();
            e.HasIndex(x => x.ExpiresAt); // supports retention cleanup job
            // BaseEntity fields
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at");
            e.Property(x => x.CreatedBy).HasColumnName("created_by");
            e.Property(x => x.UpdatedBy).HasColumnName("updated_by");
            e.Property(x => x.RowVersion).HasColumnName("row_version").IsRowVersion();
            e.Property(x => x.IsDeleted).HasColumnName("is_deleted");
            e.Property(x => x.DeletedAt).HasColumnName("deleted_at");
            e.Property(x => x.DeletedBy).HasColumnName("deleted_by");
            // GEN-ARC-09: global soft-delete filter
            e.HasQueryFilter(x => !x.IsDeleted);
        });

        // ── NotificationTemplate ───────────────────────────────────────────────
        modelBuilder.Entity<NotificationTemplate>(e =>
        {
            e.ToTable("notification_templates");
            e.HasKey(x => x.Key);
            e.Property(x => x.Key).HasColumnName("key").HasMaxLength(100);
            e.Property(x => x.TitleEn).HasColumnName("title_en").HasMaxLength(200).IsRequired();
            e.Property(x => x.TitleHi).HasColumnName("title_hi").HasMaxLength(200).IsRequired();
            e.Property(x => x.BodyEn).HasColumnName("body_en").HasMaxLength(500).IsRequired();
            e.Property(x => x.BodyHi).HasColumnName("body_hi").HasMaxLength(500).IsRequired();
            e.Property(x => x.EventType).HasColumnName("event_type").HasMaxLength(100).IsRequired();
            e.HasIndex(x => x.EventType);
            e.Property(x => x.Recipient).HasColumnName("recipient").HasMaxLength(50).IsRequired();

            // NTF-R03: seed default templates — text from spec, no PII (NTF-R08)
            e.HasData(
                new NotificationTemplate
                {
                    Key = "lead.created.owner",
                    EventType = "lead.created",
                    Recipient = "owner",
                    TitleEn = "New Enquiry",
                    TitleHi = "नई जांच",
                    BodyEn = "Someone is interested in your listing",
                    BodyHi = "कोई आपकी लिस्टिंग में रुचि रखता है",
                },
                new NotificationTemplate
                {
                    Key = "lead.status_changed.buyer",
                    EventType = "lead.status_changed",
                    Recipient = "buyer",
                    TitleEn = "Enquiry Update",
                    TitleHi = "जांच अपडेट",
                    BodyEn = "Your enquiry status has been updated",
                    BodyHi = "आपकी जांच की स्थिति अपडेट की गई है",
                },
                new NotificationTemplate
                {
                    Key = "listing.approved.lister",
                    EventType = "listing.approved",
                    Recipient = "lister",
                    TitleEn = "Listing Live!",
                    TitleHi = "लिस्टिंग लाइव!",
                    BodyEn = "Your property listing is now live",
                    BodyHi = "आपकी प्रॉपर्टी लिस्टिंग अब लाइव है",
                },
                new NotificationTemplate
                {
                    Key = "listing.rejected.lister",
                    EventType = "listing.rejected",
                    Recipient = "lister",
                    TitleEn = "Listing Needs Changes",
                    TitleHi = "लिस्टिंग में बदलाव चाहिए",
                    BodyEn = "Your listing requires attention",
                    BodyHi = "आपकी लिस्टिंग पर ध्यान देने की आवश्यकता है",
                },
                new NotificationTemplate
                {
                    Key = "kyc.approved.user",
                    EventType = "kyc.approved",
                    Recipient = "user",
                    TitleEn = "Identity Verified",
                    TitleHi = "पहचान सत्यापित",
                    BodyEn = "Your KYC verification is complete",
                    BodyHi = "आपका KYC सत्यापन पूरा हो गया है",
                },
                new NotificationTemplate
                {
                    Key = "kyc.rejected.user",
                    EventType = "kyc.rejected",
                    Recipient = "user",
                    TitleEn = "KYC Needs Attention",
                    TitleHi = "KYC में बदलाव चाहिए",
                    BodyEn = "Please review your KYC submission",
                    BodyHi = "कृपया अपनी KYC सबमिशन की समीक्षा करें",
                },
                new NotificationTemplate
                {
                    Key = "kyc.submitted.admin",
                    EventType = "kyc.submitted",
                    Recipient = "admin",
                    TitleEn = "New KYC Submission",
                    TitleHi = "नई KYC सबमिशन",
                    BodyEn = "A new KYC submission requires review",
                    BodyHi = "एक नई KYC सबमिशन की समीक्षा की आवश्यकता है",
                }
            );
        });
    }
}
