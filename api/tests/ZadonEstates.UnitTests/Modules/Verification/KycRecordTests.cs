using FluentAssertions;
using ZadonEstates.Modules.Verification.Domain.Entities;
using ZadonEstates.Shared.Domain.Exceptions;

namespace ZadonEstates.UnitTests.Modules.Verification;

/// <summary>
/// Unit tests for KycRecord domain entity state machine.
/// Rules: VER-R06, VER-R02, VER-R03, VER-R09
/// </summary>
public class KycRecordTests
{
    private static readonly Guid UserId = Guid.NewGuid();
    private static readonly Guid CityId = Guid.NewGuid();
    private static readonly Guid AdminId = Guid.NewGuid();
    private static readonly DateTimeOffset Now = new(2026, 12, 1, 8, 0, 0, TimeSpan.Zero);

    private static KycRecord MakeRecord()
    {
        return KycRecord.Create(UserId, CityId, Now);
    }

    private static void Submit(KycRecord record, DateTimeOffset? at = null)
    {
        record.SubmitForReview(
            digiLockerRefEncrypted: "ENC_DIGILOCKER==",
            aadhaarLast4: "1234",
            panEncrypted: "ENC_PAN==",
            panHash: "PANHASH",
            reraNumber: null,
            aadhaarDocKey: null,
            panDocKey: null,
            now: at ?? Now);
    }

    // VER-R06: Unverified → PendingKyc on first submission
    [Fact]
    public void VER_R06_Submit_TransitionsToKycPending()
    {
        var record = MakeRecord();
        record.Status.Should().Be(KycStatus.Unverified);

        Submit(record);

        record.Status.Should().Be(KycStatus.PendingKyc);
    }

    // VER-R06: PendingKyc → KycVerified on approval
    [Fact]
    public void VER_R06_Approve_TransitionsToKycVerified()
    {
        var record = MakeRecord();
        Submit(record);

        record.Approve(AdminId, "Documents look good.", Now);

        record.Status.Should().Be(KycStatus.KycVerified);
        record.ReviewedByAdminId.Should().Be(AdminId);
        record.ReviewNote.Should().Be("Documents look good.");
        record.ReviewedAt.Should().Be(Now);
    }

    // VER-R06: PendingKyc → KycRejected on rejection
    [Fact]
    public void VER_R06_Reject_TransitionsToKycRejected()
    {
        var record = MakeRecord();
        Submit(record);

        record.Reject(AdminId, "PAN mismatch.", Now);

        record.Status.Should().Be(KycStatus.KycRejected);
        record.ReviewedByAdminId.Should().Be(AdminId);
        record.ReviewNote.Should().Be("PAN mismatch.");
    }

    // VER-R06: KycRejected → PendingKyc on resubmit (rejection allows resubmit)
    [Fact]
    public void VER_R06_Reject_AllowsResubmit()
    {
        var record = MakeRecord();
        Submit(record);
        record.Reject(AdminId, "PAN mismatch.", Now);
        record.Status.Should().Be(KycStatus.KycRejected);

        // Resubmit: rejected state should be allowed to submit again
        Submit(record, Now.AddHours(1));

        record.Status.Should().Be(KycStatus.PendingKyc);
    }

    // VER-R06: Approve from Unverified must throw VER_INVALID_STATE_TRANSITION
    [Fact]
    public void VER_R06_Approve_ThrowsFromUnverified()
    {
        var record = MakeRecord();
        // Status is Unverified — no submission yet

        var act = () => record.Approve(AdminId, "note", Now);

        act.Should().Throw<DomainValidationException>()
            .Which.Code.Should().Be("VER_INVALID_STATE_TRANSITION");
    }

    // VER-R06: Approve on already-verified record must throw VER_INVALID_STATE_TRANSITION
    [Fact]
    public void VER_R06_ApproveAlreadyVerified_Throws()
    {
        var record = MakeRecord();
        Submit(record);
        record.Approve(AdminId, "First approval.", Now);
        record.Status.Should().Be(KycStatus.KycVerified);

        // Cannot resubmit a verified record (SubmitForReview also guards this with VER_ALREADY_VERIFIED)
        // Here we test Approve on an already-verified record (which is not PendingKyc)
        var act = () => record.Approve(AdminId, "Second approval.", Now.AddHours(1));

        act.Should().Throw<DomainValidationException>()
            .Which.Code.Should().Be("VER_INVALID_STATE_TRANSITION");
    }

    // VER-R06: SubmitForReview on a KycVerified record must throw VER_ALREADY_VERIFIED
    [Fact]
    public void VER_R06_SubmitOnVerified_ThrowsAlreadyVerified()
    {
        var record = MakeRecord();
        Submit(record);
        record.Approve(AdminId, "Approved.", Now);

        var act = () => Submit(record);

        act.Should().Throw<DomainValidationException>()
            .Which.Code.Should().Be("VER_ALREADY_VERIFIED");
    }

    // VER-R02: AadhaarLastFour stored as supplied; DigiLocker ref encrypted
    [Fact]
    public void VER_R02_SubmitForReview_StoresLastFourAndEncryptedRef()
    {
        var record = MakeRecord();
        record.SubmitForReview(
            digiLockerRefEncrypted: "ENC==",
            aadhaarLast4: "5678",
            panEncrypted: "PANENC==",
            panHash: "HASH",
            reraNumber: null,
            aadhaarDocKey: null,
            panDocKey: null,
            now: Now);

        record.AadhaarLastFour.Should().Be("5678");
        record.DigiLockerReferenceEncrypted.Should().Be("ENC==");
    }

    // VER-R03: PAN hash stored; PAN encrypted value stored
    [Fact]
    public void VER_R03_SubmitForReview_StoresEncryptedPanAndHash()
    {
        var record = MakeRecord();
        record.SubmitForReview(
            digiLockerRefEncrypted: "ENC==",
            aadhaarLast4: "5678",
            panEncrypted: "PANENC==",
            panHash: "ABC123HASH",
            reraNumber: null,
            aadhaarDocKey: null,
            panDocKey: null,
            now: Now);

        record.PanEncrypted.Should().Be("PANENC==");
        record.PanHash.Should().Be("ABC123HASH");
    }

    // VER-R09: ReviewedByAdminId and ReviewNote set on rejection
    [Fact]
    public void VER_R09_Reject_SetsAdminIdAndReason()
    {
        var record = MakeRecord();
        Submit(record);

        record.Reject(AdminId, "Blurry scan.", Now);

        record.ReviewedByAdminId.Should().Be(AdminId);
        record.ReviewNote.Should().Be("Blurry scan.");
        record.ReviewedAt.Should().Be(Now);
    }

    // GEN-ARC-08: Entity has UUID v7 Id and audit timestamps
    [Fact]
    public void GEN_ARC_08_KycRecord_HasNonEmptyId()
    {
        var record = MakeRecord();
        record.Id.Should().NotBe(Guid.Empty);
        record.CreatedAt.Should().Be(Now);
        record.UpdatedAt.Should().Be(Now);
    }
}
