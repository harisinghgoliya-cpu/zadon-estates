using FluentAssertions;
using ZadonEstates.Modules.Listings.Domain.Entities;
using ZadonEstates.Shared.Domain.Exceptions;

namespace ZadonEstates.UnitTests.Modules.Listings;

/// <summary>
/// State machine tests for Listing entity.
/// GEN-STATE-01: transitions in domain methods; unlisted transitions throw.
/// LST-T23: all allowed transitions succeed.
/// LST-T24: all disallowed transitions throw LST_INVALID_STATE_TRANSITION.
/// </summary>
public class ListingStateMachineTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 1, 10, 0, 0, TimeSpan.Zero);
    private static readonly Guid OwnerId = Guid.NewGuid();
    private static readonly Guid AdminId = Guid.NewGuid();

    private static Listing CreateDraftListing()
    {
        return Listing.Create(
            ownerId: OwnerId,
            cityId: Guid.NewGuid(),
            localityId: Guid.NewGuid(),
            landmarkId: null,
            type: ListingType.Plot,
            title: "Valid Listing Title Min",
            description: new string('x', 50),
            priceInPaise: 500_00_00000L,  // ₹50 lakh in paise
            areaSqM: 100m,
            origAreaValue: 100m,
            origUnit: AreaUnit.SqMetres,
            addressLine: null,
            reraNumber: null,
            now: Now);
    }

    private static Listing CreateDraftWithPhotos(int photoCount)
    {
        var listing = CreateDraftListing();
        for (var i = 0; i < photoCount; i++)
        {
            listing.AddPhoto(Now);
        }

        return listing;
    }

    // ===== Allowed transitions (LST-T23) =====

    // LST-T23 / LST-T07: Draft → PendingReview with 3+ photos
    [Fact]
    public void LST_T23_Draft_SubmitForReview_WithThreePhotos_TransitionsToPendingReview()
    {
        var listing = CreateDraftWithPhotos(3);
        listing.SubmitForReview(Now);
        listing.Status.Should().Be(ListingStatus.PendingReview);
        listing.SubmittedAt.Should().Be(Now);
    }

    // LST-T23 / LST-T08: PendingReview → Active
    [Fact]
    public void LST_T23_PendingReview_Approve_TransitionsToActive()
    {
        var listing = CreateDraftWithPhotos(3);
        listing.SubmitForReview(Now);
        listing.Approve(Now);
        listing.Status.Should().Be(ListingStatus.Active);
        listing.ApprovedAt.Should().Be(Now);
    }

    // LST-T23 / LST-T09: PendingReview → Draft (reject)
    [Fact]
    public void LST_T23_PendingReview_Reject_TransitionsToDraft()
    {
        var listing = CreateDraftWithPhotos(3);
        listing.SubmitForReview(Now);
        listing.Reject("Missing required information", Now);
        listing.Status.Should().Be(ListingStatus.Draft);
        listing.RejectionReason.Should().Be("Missing required information");
        listing.RejectedAt.Should().Be(Now);
    }

    // LST-T23 / LST-T10: Active → Inactive
    [Fact]
    public void LST_T23_Active_Deactivate_TransitionsToInactive()
    {
        var listing = CreateDraftWithPhotos(3);
        listing.SubmitForReview(Now);
        listing.Approve(Now);
        listing.Deactivate(Now);
        listing.Status.Should().Be(ListingStatus.Inactive);
    }

    // LST-T23 / LST-T11: Inactive → Active
    [Fact]
    public void LST_T23_Inactive_Reactivate_TransitionsToActive()
    {
        var listing = CreateDraftWithPhotos(3);
        listing.SubmitForReview(Now);
        listing.Approve(Now);
        listing.Deactivate(Now);
        listing.Reactivate(Now);
        listing.Status.Should().Be(ListingStatus.Active);
    }

    // Delete from each non-deleted status is allowed
    [Theory]
    [InlineData("Draft")]
    [InlineData("PendingReview")]
    [InlineData("Active")]
    [InlineData("Inactive")]
    public void LST_T23_Delete_FromAnyNonDeletedStatus_Succeeds(string fromStatus)
    {
        var listing = CreateDraftWithPhotos(3);
        if (fromStatus is "PendingReview" or "Active" or "Inactive")
        {
            listing.SubmitForReview(Now);
        }

        if (fromStatus is "Active" or "Inactive")
        {
            listing.Approve(Now);
        }

        if (fromStatus is "Inactive")
        {
            listing.Deactivate(Now);
        }

        listing.Delete(AdminId, Now);
        listing.Status.Should().Be(ListingStatus.Deleted);
        listing.IsDeleted.Should().BeTrue();
        listing.DeletedAt.Should().Be(Now);
        listing.DeletedBy.Should().Be(AdminId);
    }

    // ===== Disallowed transitions (LST-T24) =====

    // LST-T23: SubmitForReview from Active (invalid) → 409 LST_INVALID_STATE_TRANSITION
    [Fact]
    public void LST_T23_SubmitForReview_FromActive_ThrowsInvalidStateTransition()
    {
        var listing = CreateDraftWithPhotos(3);
        listing.SubmitForReview(Now);
        listing.Approve(Now);

        var act = () => listing.SubmitForReview(Now);
        act.Should().Throw<DomainValidationException>()
            .Which.Code.Should().Be("LST_INVALID_STATE_TRANSITION");
    }

    // LST-T24: Approve from Draft (invalid) → 409 LST_INVALID_STATE_TRANSITION
    [Fact]
    public void LST_T24_Approve_FromDraft_ThrowsInvalidStateTransition()
    {
        var listing = CreateDraftListing();

        var act = () => listing.Approve(Now);
        act.Should().Throw<DomainValidationException>()
            .Which.Code.Should().Be("LST_INVALID_STATE_TRANSITION");
    }

    [Fact]
    public void LST_T24_Approve_FromActive_ThrowsInvalidStateTransition()
    {
        var listing = CreateDraftWithPhotos(3);
        listing.SubmitForReview(Now);
        listing.Approve(Now);

        var act = () => listing.Approve(Now);
        act.Should().Throw<DomainValidationException>()
            .Which.Code.Should().Be("LST_INVALID_STATE_TRANSITION");
    }

    [Fact]
    public void LST_T24_Reject_FromDraft_ThrowsInvalidStateTransition()
    {
        var listing = CreateDraftListing();

        var act = () => listing.Reject("some reason", Now);
        act.Should().Throw<DomainValidationException>()
            .Which.Code.Should().Be("LST_INVALID_STATE_TRANSITION");
    }

    [Fact]
    public void LST_T24_Deactivate_FromDraft_ThrowsInvalidStateTransition()
    {
        var listing = CreateDraftListing();

        var act = () => listing.Deactivate(Now);
        act.Should().Throw<DomainValidationException>()
            .Which.Code.Should().Be("LST_INVALID_STATE_TRANSITION");
    }

    [Fact]
    public void LST_T24_Reactivate_FromDraft_ThrowsInvalidStateTransition()
    {
        var listing = CreateDraftListing();

        var act = () => listing.Reactivate(Now);
        act.Should().Throw<DomainValidationException>()
            .Which.Code.Should().Be("LST_INVALID_STATE_TRANSITION");
    }

    [Fact]
    public void LST_T24_Reactivate_FromActive_ThrowsInvalidStateTransition()
    {
        var listing = CreateDraftWithPhotos(3);
        listing.SubmitForReview(Now);
        listing.Approve(Now);

        var act = () => listing.Reactivate(Now);
        act.Should().Throw<DomainValidationException>()
            .Which.Code.Should().Be("LST_INVALID_STATE_TRANSITION");
    }

    // Delete from Deleted throws
    [Fact]
    public void LST_T24_Delete_FromDeleted_ThrowsInvalidStateTransition()
    {
        var listing = CreateDraftListing();
        listing.Delete(AdminId, Now);

        var act = () => listing.Delete(AdminId, Now);
        act.Should().Throw<DomainValidationException>()
            .Which.Code.Should().Be("LST_INVALID_STATE_TRANSITION");
    }

    // ===== Photo count checks (LST-T05, LST-T06) =====

    // LST-T05: Submit Draft with 0 photos → 422 LST_INSUFFICIENT_PHOTOS
    [Fact]
    public void LST_T05_SubmitForReview_WithZeroPhotos_ThrowsInsufficientPhotos()
    {
        var listing = CreateDraftListing();

        var act = () => listing.SubmitForReview(Now);
        act.Should().Throw<DomainValidationException>()
            .Which.Code.Should().Be("LST_INSUFFICIENT_PHOTOS");
    }

    // LST-T06: Submit Draft with 2 photos → 422 LST_INSUFFICIENT_PHOTOS
    [Fact]
    public void LST_T06_SubmitForReview_WithTwoPhotos_ThrowsInsufficientPhotos()
    {
        var listing = CreateDraftWithPhotos(2);

        var act = () => listing.SubmitForReview(Now);
        act.Should().Throw<DomainValidationException>()
            .Which.Code.Should().Be("LST_INSUFFICIENT_PHOTOS");
    }

    // AddPhoto / RemovePhoto helpers
    [Fact]
    public void AddPhoto_IncrementsPhotoCount()
    {
        var listing = CreateDraftListing();
        listing.AddPhoto(Now);
        listing.PhotoCount.Should().Be(1);
    }

    [Fact]
    public void RemovePhoto_DecrementsPhotoCount_ButNotBelowZero()
    {
        var listing = CreateDraftListing();
        listing.RemovePhoto(Now);
        listing.PhotoCount.Should().Be(0);
    }

    // UpdateMinorFields only allowed on Active
    [Fact]
    public void UpdateMinorFields_OnDraft_ThrowsInvalidStateTransition()
    {
        var listing = CreateDraftListing();
        var act = () => listing.UpdateMinorFields("New description that is long enough to pass validation", 100L, Now);
        act.Should().Throw<DomainValidationException>()
            .Which.Code.Should().Be("LST_INVALID_STATE_TRANSITION");
    }

    [Fact]
    public void UpdateMinorFields_OnActive_Succeeds()
    {
        var listing = CreateDraftWithPhotos(3);
        listing.SubmitForReview(Now);
        listing.Approve(Now);

        listing.UpdateMinorFields("Updated description that is long enough here", 999L, Now);
        listing.Description.Should().Be("Updated description that is long enough here");
        listing.PriceInPaise.Should().Be(999L);
    }
}
