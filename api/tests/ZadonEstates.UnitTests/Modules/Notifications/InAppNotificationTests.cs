using FluentAssertions;
using ZadonEstates.Modules.Notifications.Domain.Entities;

namespace ZadonEstates.UnitTests.Modules.Notifications;

/// <summary>
/// Unit tests for InAppNotification entity.
/// NTF-R04: InApp cannot be opted out.
/// NTF-R05: ExpiresAt = createdAt + retentionDays.
/// </summary>
public class InAppNotificationTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 1, 10, 0, 0, TimeSpan.Zero);
    private static readonly Guid UserId = Guid.NewGuid();
    private const int RetentionDays = 90;

    private static InAppNotification CreateNotification(
        Guid? userId = null,
        int retentionDays = RetentionDays,
        DateTimeOffset? now = null)
    {
        return InAppNotification.Create(
            userId ?? UserId,
            cityId: null,
            eventType: "lead.created",
            templateKey: "lead.created.owner",
            title: "New Enquiry",
            body: "Someone is interested in your listing",
            retentionDays: retentionDays,
            now: now ?? Now);
    }

    // NTF_Create_SetsUnread
    [Fact]
    public void NTF_Create_SetsUnread()
    {
        var notification = CreateNotification();

        notification.IsRead.Should().BeFalse();
        notification.ReadAt.Should().BeNull();
    }

    // NTF_Create_SetsExpiresAtFromRetentionDays (NTF-R05)
    [Fact]
    public void NTF_Create_SetsExpiresAt_FromRetentionDays()
    {
        var notification = CreateNotification(retentionDays: 90);

        notification.ExpiresAt.Should().Be(Now.AddDays(90));
    }

    // NTF_Create_SetsCreatedAt
    [Fact]
    public void NTF_Create_SetsCreatedAt()
    {
        var notification = CreateNotification(now: Now);

        notification.CreatedAt.Should().Be(Now);
        notification.UpdatedAt.Should().Be(Now);
    }

    // NTF_Create_SetsUserId
    [Fact]
    public void NTF_Create_SetsUserId()
    {
        var notification = CreateNotification(userId: UserId);

        notification.UserId.Should().Be(UserId);
    }

    // NTF_MarkRead_SetsReadAndTimestamp
    [Fact]
    public void NTF_MarkRead_SetsReadAndTimestamp()
    {
        var notification = CreateNotification();
        var readAt = Now.AddMinutes(5);

        notification.MarkRead(readAt);

        notification.IsRead.Should().BeTrue();
        notification.ReadAt.Should().Be(readAt);
        notification.UpdatedAt.Should().Be(readAt);
    }

    // NTF_MarkRead_IdempotentOnAlreadyRead
    [Fact]
    public void NTF_MarkRead_IdempotentOnAlreadyRead()
    {
        var notification = CreateNotification();
        var firstRead = Now.AddMinutes(5);
        var secondRead = Now.AddMinutes(10);

        notification.MarkRead(firstRead);
        notification.MarkRead(secondRead); // second call should be a no-op

        notification.IsRead.Should().BeTrue();
        notification.ReadAt.Should().Be(firstRead);       // unchanged
        notification.UpdatedAt.Should().Be(firstRead);    // unchanged
    }

    // NTF_Create_GeneratesUniqueId
    [Fact]
    public void NTF_Create_GeneratesUniqueId()
    {
        var n1 = CreateNotification();
        var n2 = CreateNotification();

        n1.Id.Should().NotBe(n2.Id);
        n1.Id.Should().NotBe(Guid.Empty);
    }

    // NTF_Create_CopiesFields
    [Fact]
    public void NTF_Create_CopiesAllFields()
    {
        var notification = InAppNotification.Create(
            userId: UserId,
            cityId: Guid.NewGuid(),
            eventType: "listing.approved",
            templateKey: "listing.approved.lister",
            title: "Listing Live!",
            body: "Your property listing is now live",
            retentionDays: 30,
            now: Now);

        notification.EventType.Should().Be("listing.approved");
        notification.TemplateKey.Should().Be("listing.approved.lister");
        notification.Title.Should().Be("Listing Live!");
        notification.Body.Should().Be("Your property listing is now live");
        notification.ExpiresAt.Should().Be(Now.AddDays(30));
        notification.IsDeleted.Should().BeFalse();
    }
}
