using FluentAssertions;
using ZadonEstates.Modules.Leads.Application.Commands.CreateLead;

namespace ZadonEstates.UnitTests.Modules.Leads;

/// <summary>
/// Validator tests for CreateLeadCommand.
/// LDS-R03: message max 500 chars.
/// </summary>
public class CreateLeadValidatorTests
{
    private readonly CreateLeadCommandValidator _validator = new();

    private static readonly Guid ValidListingId = Guid.NewGuid();
    private static readonly Guid ValidActorId = Guid.NewGuid();

    // LDS_CreateLead_ValidMessage_Passes
    [Fact]
    public async Task LDS_CreateLead_ValidMessage_Passes()
    {
        var cmd = new CreateLeadCommand(ValidListingId, ValidActorId, "I am interested in this property.");
        var result = await _validator.ValidateAsync(cmd);
        result.IsValid.Should().BeTrue();
    }

    // LDS_CreateLead_NullMessage_Passes (message is optional)
    [Fact]
    public async Task LDS_CreateLead_NullMessage_Passes()
    {
        var cmd = new CreateLeadCommand(ValidListingId, ValidActorId, null);
        var result = await _validator.ValidateAsync(cmd);
        result.IsValid.Should().BeTrue();
    }

    // LDS_CreateLead_MessageTooLong_Fails (> 500 chars)
    [Fact]
    public async Task LDS_CreateLead_MessageTooLong_Fails()
    {
        var longMessage = new string('x', 501);
        var cmd = new CreateLeadCommand(ValidListingId, ValidActorId, longMessage);
        var result = await _validator.ValidateAsync(cmd);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Message");
    }

    // LDS_CreateLead_MessageExactly500_Passes
    [Fact]
    public async Task LDS_CreateLead_MessageExactly500_Passes()
    {
        var exactMessage = new string('x', 500);
        var cmd = new CreateLeadCommand(ValidListingId, ValidActorId, exactMessage);
        var result = await _validator.ValidateAsync(cmd);
        result.IsValid.Should().BeTrue();
    }

    // LDS_CreateLead_EmptyListingId_Fails
    [Fact]
    public async Task LDS_CreateLead_EmptyListingId_Fails()
    {
        var cmd = new CreateLeadCommand(Guid.Empty, ValidActorId, null);
        var result = await _validator.ValidateAsync(cmd);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "ListingId");
    }

    // LDS_CreateLead_EmptyActorId_Fails
    [Fact]
    public async Task LDS_CreateLead_EmptyActorId_Fails()
    {
        var cmd = new CreateLeadCommand(ValidListingId, Guid.Empty, null);
        var result = await _validator.ValidateAsync(cmd);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "ActorId");
    }
}
