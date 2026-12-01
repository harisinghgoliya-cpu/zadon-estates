namespace ZadonEstates.UnitTests.Modules.Listings;

/// <summary>
/// State machine tests for Listing entity (LST-T23, LST-T24, GEN-STATE-01)
/// TST-06: Every allowed transition tested; every disallowed pair tested.
/// </summary>
public class ListingStateMachineTests
{
    // LST-T23: Every ALLOWED transition in rulebook 7.4 succeeds + is audited
    [Theory(Skip = "Implement in Sprint 2 — requires Listing entity")]
    [InlineData("Draft", "Submit", "InReview")]
    [InlineData("Draft", "Delete", "Deleted")]
    [InlineData("InReview", "AutoApprove", "Live")]
    [InlineData("InReview", "Reject", "Rejected")]
    [InlineData("Rejected", "EditAndResubmit", "InReview")]
    [InlineData("Live", "Pause", "Paused")]
    [InlineData("Paused", "Resume", "Live")]
    [InlineData("Live", "MajorEdit", "InReview")]
    [InlineData("Live", "MarkSold", "Sold")]
    [InlineData("Paused", "MarkSold", "Sold")]
    public void LST_T23_AllowedTransition_Succeeds(string from, string action, string expectedTo) { }

    // LST-T24: Transitions NOT in rulebook 7.4 must throw LST_INVALID_STATE_TRANSITION (409)
    [Theory(Skip = "Implement in Sprint 2 — requires Listing entity")]
    [InlineData("Draft", "MarkSold")]
    [InlineData("Draft", "Pause")]
    [InlineData("InReview", "Pause")]
    [InlineData("Sold", "Live")]
    [InlineData("Deleted", "Submit")]
    public void LST_T24_DisallowedTransition_Throws_InvalidStateTransition(string from, string action) { }
}
