using FluentAssertions;
using ZadonEstates.Modules.Identity.Application.Commands.RequestOtp;

namespace ZadonEstates.UnitTests.Modules.Identity.Validators;

/// <summary>
/// Unit tests for RequestOtpCommandValidator.
/// Rules: GEN-VAL-02
/// Scenarios: IDN-T01, IDN-T02
/// </summary>
public class RequestOtpValidatorTests
{
    private readonly RequestOtpCommandValidator _validator = new();

    // IDN-T01: Valid Indian mobile passes validation
    [Theory]
    [InlineData("+919829012345")]  // Rajasthan mobile starting with 9
    [InlineData("+916261234567")]  // starting with 6
    [InlineData("+917001234567")]  // starting with 7
    [InlineData("+918001234567")]  // starting with 8
    public void IDN_T01_ValidIndianMobile_PassesValidation(string phone)
    {
        var result = _validator.Validate(new RequestOtpCommand(phone));
        result.IsValid.Should().BeTrue();
    }

    // IDN-T02: Non-Indian or invalid numbers → validation fails
    [Theory]
    [InlineData("+449829012345")]   // non-Indian (+44)
    [InlineData("+91123456789")]    // 9 digits after +91 (must be 10)
    [InlineData("9829012345")]      // no country code
    [InlineData("abcdefghijk")]     // letters
    [InlineData("+91512345678")]    // starts with 5 — not 6–9
    [InlineData("")]                // empty
    [InlineData("+910829012345")]   // starts with 0 — not 6–9
    public void IDN_T02_InvalidPhoneNumber_FailsValidation(string phone)
    {
        var result = _validator.Validate(new RequestOtpCommand(phone));
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.ErrorCode == "COMMON_VALIDATION_FAILED");
    }
}
