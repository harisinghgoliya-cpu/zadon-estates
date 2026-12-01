using FluentAssertions;
using ZadonEstates.Modules.Admin.Application.Commands.CreateLocality;

namespace ZadonEstates.UnitTests.Modules.Admin;

/// <summary>
/// Validator tests for CreateLocalityCommand.
/// ADM_CreateLocality_Valid_Passes
/// ADM_CreateLocality_EmptyName_Fails
/// ADM_CreateLocality_EmptyCityId_Fails
/// </summary>
public class CreateLocalityValidatorTests
{
    private readonly CreateLocalityCommandValidator _sut = new();

    private static CreateLocalityCommand ValidCommand()
    {
        return new CreateLocalityCommand(
            ActorId: Guid.NewGuid(),
            CityId: Guid.NewGuid(),
            Name: "Piprali Road",
            NameHi: "पिपराली रोड",
            Lat: 27.6200,
            Lng: 75.1500);
    }

    // ADM_CreateLocality_Valid_Passes
    [Fact]
    public void ADM_CreateLocality_Valid_Passes()
    {
        var result = _sut.Validate(ValidCommand());
        result.IsValid.Should().BeTrue();
    }

    // ADM_CreateLocality_EmptyName_Fails
    [Fact]
    public void ADM_CreateLocality_EmptyName_Fails()
    {
        var cmd = ValidCommand() with { Name = "" };
        var result = _sut.Validate(cmd);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(cmd.Name));
    }

    // ADM_CreateLocality_EmptyName_Fails (whitespace variant)
    [Fact]
    public void ADM_CreateLocality_WhitespaceName_Fails()
    {
        var cmd = ValidCommand() with { Name = "   " };
        var result = _sut.Validate(cmd);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(cmd.Name));
    }

    // ADM_CreateLocality_EmptyCityId_Fails
    [Fact]
    public void ADM_CreateLocality_EmptyCityId_Fails()
    {
        var cmd = ValidCommand() with { CityId = Guid.Empty };
        var result = _sut.Validate(cmd);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(cmd.CityId));
    }

    // Empty ActorId → fail
    [Fact]
    public void ADM_CreateLocality_EmptyActorId_Fails()
    {
        var cmd = ValidCommand() with { ActorId = Guid.Empty };
        var result = _sut.Validate(cmd);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(cmd.ActorId));
    }

    // Name too long (> 100) → fail
    [Fact]
    public void ADM_CreateLocality_NameTooLong_Fails()
    {
        var cmd = ValidCommand() with { Name = new string('x', 101) };
        var result = _sut.Validate(cmd);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(cmd.Name));
    }

    // Name exactly 100 chars → pass
    [Fact]
    public void ADM_CreateLocality_NameExactly100Chars_Passes()
    {
        var cmd = ValidCommand() with { Name = new string('x', 100) };
        var result = _sut.Validate(cmd);
        result.IsValid.Should().BeTrue();
    }

    // Invalid latitude → fail
    [Fact]
    public void ADM_CreateLocality_LatOutOfRange_Fails()
    {
        var cmd = ValidCommand() with { Lat = 91.0 };
        var result = _sut.Validate(cmd);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(cmd.Lat));
    }

    // Invalid longitude → fail
    [Fact]
    public void ADM_CreateLocality_LngOutOfRange_Fails()
    {
        var cmd = ValidCommand() with { Lng = -181.0 };
        var result = _sut.Validate(cmd);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(cmd.Lng));
    }
}
