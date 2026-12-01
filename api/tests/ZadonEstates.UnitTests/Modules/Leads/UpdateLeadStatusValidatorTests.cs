using FluentAssertions;
using ZadonEstates.Modules.Leads.Application.Commands.UpdateLeadStatus;

namespace ZadonEstates.UnitTests.Modules.Leads;

/// <summary>
/// Validator tests for UpdateLeadStatusCommand.
/// LDS-R04: valid action enum values.
/// LDS-R05: leadId and actorId required.
/// </summary>
public class UpdateLeadStatusValidatorTests
{
    private readonly UpdateLeadStatusCommandValidator _validator = new();

    private static readonly Guid ValidLeadId = Guid.NewGuid();
    private static readonly Guid ValidActorId = Guid.NewGuid();

    // LDS_UpdateStatus_Valid_Passes
    [Theory]
    [InlineData(LeadStatusAction.MarkContacted)]
    [InlineData(LeadStatusAction.Qualify)]
    [InlineData(LeadStatusAction.Close)]
    public async Task LDS_UpdateStatus_Valid_Passes(LeadStatusAction action)
    {
        var cmd = new UpdateLeadStatusCommand(ValidLeadId, ValidActorId, action, Note: null);
        var result = await _validator.ValidateAsync(cmd);
        result.IsValid.Should().BeTrue();
    }

    // LDS_UpdateStatus_EmptyLeadId_Fails
    [Fact]
    public async Task LDS_UpdateStatus_EmptyLeadId_Fails()
    {
        var cmd = new UpdateLeadStatusCommand(Guid.Empty, ValidActorId, LeadStatusAction.MarkContacted, null);
        var result = await _validator.ValidateAsync(cmd);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "LeadId");
    }

    // LDS_UpdateStatus_EmptyActorId_Fails
    [Fact]
    public async Task LDS_UpdateStatus_EmptyActorId_Fails()
    {
        var cmd = new UpdateLeadStatusCommand(ValidLeadId, Guid.Empty, LeadStatusAction.MarkContacted, null);
        var result = await _validator.ValidateAsync(cmd);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "ActorId");
    }

    // LDS_UpdateStatus_WithNote_Passes
    [Fact]
    public async Task LDS_UpdateStatus_WithNote_Passes()
    {
        var cmd = new UpdateLeadStatusCommand(ValidLeadId, ValidActorId, LeadStatusAction.Close, "Deal done");
        var result = await _validator.ValidateAsync(cmd);
        result.IsValid.Should().BeTrue();
    }
}
