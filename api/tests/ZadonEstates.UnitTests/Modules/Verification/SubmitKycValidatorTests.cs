using FluentAssertions;
using ZadonEstates.Modules.Verification.Application.Commands.SubmitKyc;

namespace ZadonEstates.UnitTests.Modules.Verification;

/// <summary>
/// Unit tests for SubmitKycCommandValidator.
/// Rules: VER-R02, VER-R03
/// </summary>
public class SubmitKycValidatorTests
{
    private readonly SubmitKycCommandValidator _validator = new();

    private static SubmitKycCommand MakeCommand(
        string digiLockerRef = "DL-REF-001",
        string aadhaarLastFour = "1234",
        string pan = "ABCDE1234F",
        string? reraNumber = null)
    {
        return new SubmitKycCommand(
            ActorId: Guid.NewGuid(),
            DigiLockerReference: digiLockerRef,
            AadhaarLastFour: aadhaarLastFour,
            Pan: pan,
            ReraNumber: reraNumber,
            AadhaarDoc: null,
            AadhaarDocFileName: null,
            PanDoc: null,
            PanDocFileName: null);
    }

    // VER-R03: valid PAN format passes validation
    [Fact]
    public void VER_Kyc_ValidPan_Passes()
    {
        var command = MakeCommand(pan: "ABCDE1234F");

        var result = _validator.Validate(command);

        result.IsValid.Should().BeTrue();
    }

    // VER-R03: PAN in wrong format fails validation
    [Theory]
    [InlineData("abcde1234f")]   // lowercase
    [InlineData("ABCDE12345")]   // last char not letter
    [InlineData("1BCDE1234F")]   // first char not letter
    [InlineData("ABCDE123F")]    // only 3 digits
    [InlineData("")]
    [InlineData("ABCDE12345F")]  // extra digit
    public void VER_Kyc_InvalidPanFormat_Fails(string invalidPan)
    {
        var command = MakeCommand(pan: invalidPan);

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.ErrorCode == "VER_PAN_FORMAT_INVALID");
    }

    // VER-R02: Aadhaar last-four must be exactly 4 digits
    [Theory]
    [InlineData("123")]       // too short
    [InlineData("12345")]     // too long
    [InlineData("12AB")]      // contains letters
    [InlineData("")]          // empty
    [InlineData("1 23")]      // contains space
    public void VER_Kyc_AadhaarLastFourNotFourDigits_Fails(string invalidLastFour)
    {
        var command = MakeCommand(aadhaarLastFour: invalidLastFour);

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.ErrorCode == "VER_AADHAAR_LAST_FOUR_INVALID");
    }

    // VER-R02: empty DigiLocker reference fails
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void VER_Kyc_EmptyDigiLockerRef_Fails(string emptyRef)
    {
        var command = MakeCommand(digiLockerRef: emptyRef);

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.ErrorCode == "VER_DIGILOCKER_REF_REQUIRED");
    }

    // All valid — full happy-path
    [Fact]
    public void VER_Kyc_AllFieldsValid_Passes()
    {
        var command = MakeCommand(
            digiLockerRef: "ABC-123",
            aadhaarLastFour: "9999",
            pan: "ZYXWV5432A",
            reraNumber: "RERA/HR/2024/0001");

        var result = _validator.Validate(command);

        result.IsValid.Should().BeTrue();
    }
}
