using FluentAssertions;
using ZadonEstates.Modules.Listings.Application.Commands.CreateListing;
using ZadonEstates.Modules.Listings.Domain.Entities;

namespace ZadonEstates.UnitTests.Modules.Listings.Validators;

/// <summary>
/// Validator tests for CreateListingCommand.
/// LST-T02: price 0 → validation fail
/// LST-T03: title 9 chars → validation fail
/// LST-T04: title 101 chars → validation fail
/// LST-R08: description 49 chars → validation fail
/// </summary>
public class CreateListingValidatorTests
{
    private readonly CreateListingCommandValidator _sut = new();

    private static CreateListingCommand ValidCommand()
    {
        return new CreateListingCommand(
            OwnerId: Guid.NewGuid(),
            CityId: Guid.NewGuid(),
            LocalityId: Guid.NewGuid(),
            LandmarkId: null,
            Type: ListingType.Plot,
            Title: "Valid Listing Title Here",   // 24 chars — passes 10–100
            Description: new string('x', 50),    // exactly 50 chars — passes 50–2000
            PriceInPaise: 500_00_00000L,
            OriginalAreaValue: 100m,
            OriginalAreaUnit: AreaUnit.SqMetres,
            AreaInSqMetres: 100m,
            AddressLine: null,
            ReraNumber: null);
    }

    // Valid command passes
    [Fact]
    public void ValidCommand_PassesValidation()
    {
        var result = _sut.Validate(ValidCommand());
        result.IsValid.Should().BeTrue();
    }

    // LST-T02: price 0 → fail
    [Fact]
    public void LST_T02_PriceZero_FailsValidation()
    {
        var cmd = ValidCommand() with { PriceInPaise = 0 };
        var result = _sut.Validate(cmd);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(cmd.PriceInPaise));
    }

    // LST-T02: negative price → fail
    [Fact]
    public void LST_T02_PriceNegative_FailsValidation()
    {
        var cmd = ValidCommand() with { PriceInPaise = -1 };
        var result = _sut.Validate(cmd);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(cmd.PriceInPaise));
    }

    // LST-T03: title 9 chars → fail
    [Fact]
    public void LST_T03_TitleNineChars_FailsValidation()
    {
        var cmd = ValidCommand() with { Title = "123456789" }; // 9 chars
        var result = _sut.Validate(cmd);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(cmd.Title));
    }

    // LST-T04: title 101 chars → fail
    [Fact]
    public void LST_T04_TitleOneHundredOneChars_FailsValidation()
    {
        var cmd = ValidCommand() with { Title = new string('x', 101) };
        var result = _sut.Validate(cmd);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(cmd.Title));
    }

    // LST-R08: description exactly 49 chars → fail
    [Fact]
    public void LST_R08_Description49Chars_FailsValidation()
    {
        var cmd = ValidCommand() with { Description = new string('y', 49) };
        var result = _sut.Validate(cmd);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(cmd.Description));
    }

    // LST-R08: description 2001 chars → fail
    [Fact]
    public void LST_R08_Description2001Chars_FailsValidation()
    {
        var cmd = ValidCommand() with { Description = new string('y', 2001) };
        var result = _sut.Validate(cmd);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(cmd.Description));
    }

    // Title exactly 10 chars → pass
    [Fact]
    public void LST_R08_TitleExactlyTenChars_PassesValidation()
    {
        var cmd = ValidCommand() with { Title = "1234567890" }; // 10 chars
        var result = _sut.Validate(cmd);
        result.IsValid.Should().BeTrue();
    }

    // Title exactly 100 chars → pass
    [Fact]
    public void LST_R08_TitleExactlyOneHundredChars_PassesValidation()
    {
        var cmd = ValidCommand() with { Title = new string('x', 100) };
        var result = _sut.Validate(cmd);
        result.IsValid.Should().BeTrue();
    }

    // Description exactly 50 chars → pass
    [Fact]
    public void LST_R08_DescriptionExactlyFiftyChars_PassesValidation()
    {
        var cmd = ValidCommand() with { Description = new string('x', 50) };
        var result = _sut.Validate(cmd);
        result.IsValid.Should().BeTrue();
    }

    // Area zero → fail
    [Fact]
    public void LST_R03_AreaZero_FailsValidation()
    {
        var cmd = ValidCommand() with { OriginalAreaValue = 0m, AreaInSqMetres = 0m };
        var result = _sut.Validate(cmd);
        result.IsValid.Should().BeFalse();
    }

    // Empty OwnerId → fail
    [Fact]
    public void EmptyOwnerId_FailsValidation()
    {
        var cmd = ValidCommand() with { OwnerId = Guid.Empty };
        var result = _sut.Validate(cmd);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(cmd.OwnerId));
    }
}
