using FluentAssertions;
using Microsoft.Extensions.Time.Testing;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using ZadonEstates.Modules.Identity.Application.Abstractions;
using ZadonEstates.Modules.Identity.Application.Commands.UpdateProfile;
using ZadonEstates.Modules.Identity.Domain.Entities;
using ZadonEstates.Shared.Application.Audit;
using ZadonEstates.Shared.Application.Exceptions;

namespace ZadonEstates.UnitTests.Modules.Identity.Commands;

/// <summary>
/// Unit tests for UpdateProfileCommandHandler.
/// Rules: IDN-R05, IDN-T23
/// Scenarios: IDN-T23 (concurrent update), IDN-R05 (name validation)
/// </summary>
public class UpdateProfileCommandHandlerTests
{
    private readonly IUserRepository _userRepo = Substitute.For<IUserRepository>();
    private readonly IIdentityUnitOfWork _uow = Substitute.For<IIdentityUnitOfWork>();
    private readonly IAuditWriter _auditWriter = Substitute.For<IAuditWriter>();
    private readonly FakeTimeProvider _time = new();

    private static readonly Guid CityId = Guid.NewGuid();

    private UpdateProfileCommandHandler CreateHandler()
    {
        return new UpdateProfileCommandHandler(_userRepo, _uow, _auditWriter, _time);
    }

    private static User MakeUser()
    {
        return User.Register("ENC==", "HASH", "Old Name", "hi", CityId, "v1", DateTimeOffset.UtcNow);
    }

    // IDN-T23: concurrent update — UoW translates DbUpdateConcurrencyException → ConflictException COMMON_CONFLICT_VERSION
    [Fact]
    public async Task IDN_T23_ConcurrentUpdate_ThrowsConflictException()
    {
        var user = MakeUser();
        _userRepo.FindByIdAsync(user.Id, Arg.Any<CancellationToken>()).Returns(user);
        // UoW contract: SaveChangesAsync throws ConflictException when concurrency conflict occurs (IDN-T23)
        _uow.SaveChangesAsync(Arg.Any<CancellationToken>())
            .ThrowsAsync(new ConflictException("COMMON_CONFLICT_VERSION", "Profile was updated by another request."));

        var cmd = new UpdateProfileCommand(user.Id, "New Name", "en", CityId, RowVersion: 999u);
        var act = async () => await CreateHandler().Handle(cmd, CancellationToken.None);

        var ex = await act.Should().ThrowAsync<ConflictException>();
        ex.Which.Code.Should().Be("COMMON_CONFLICT_VERSION");
    }

    // Audit event PROFILE_UPDATED written with changed fields
    [Fact]
    public async Task AUD_01_ProfileUpdated_AuditEventWrittenWithChangedFields()
    {
        var oldCityId = Guid.NewGuid();
        var newCityId = Guid.NewGuid();
        var user = User.Register("ENC==", "HASH", "Old Name", "hi", oldCityId, "v1", DateTimeOffset.UtcNow);
        _userRepo.FindByIdAsync(user.Id, Arg.Any<CancellationToken>()).Returns(user);

        var cmd = new UpdateProfileCommand(user.Id, "New Name", "en", newCityId, RowVersion: 1u);
        await CreateHandler().Handle(cmd, CancellationToken.None);

        await _auditWriter.Received(1).WriteAsync(
            Arg.Is<AuditEvent>(e =>
                e.EventName == "PROFILE_UPDATED" &&
                e.Module == "Identity" &&
                e.EntityId == user.Id &&
                e.EntityType == "User" &&
                e.ChangedFields != null &&
                e.ChangedFields.ContainsKey("name") &&
                e.ChangedFields.ContainsKey("preferredLanguage") &&
                e.ChangedFields.ContainsKey("homeCityId")),
            Arg.Any<CancellationToken>());
    }

    // Audit: no changed fields dict when nothing changes
    [Fact]
    public async Task AUD_04_ProfileUpdated_NoChangedFields_WhenNothingChanged()
    {
        var user = User.Register("ENC==", "HASH", "Same Name", "hi", CityId, "v1", DateTimeOffset.UtcNow);
        _userRepo.FindByIdAsync(user.Id, Arg.Any<CancellationToken>()).Returns(user);

        var cmd = new UpdateProfileCommand(user.Id, "Same Name", "hi", CityId, RowVersion: 1u);
        await CreateHandler().Handle(cmd, CancellationToken.None);

        await _auditWriter.Received(1).WriteAsync(
            Arg.Is<AuditEvent>(e =>
                e.EventName == "PROFILE_UPDATED" &&
                (e.ChangedFields == null || e.ChangedFields.Count == 0)),
            Arg.Any<CancellationToken>());
    }
}

/// <summary>
/// Validator tests for UpdateProfileCommand (IDN-R05).
/// </summary>
public class UpdateProfileCommandValidatorTests
{
    private readonly UpdateProfileCommandValidator _validator = new();
    private static readonly Guid ValidCityId = Guid.NewGuid();
    private static readonly Guid ValidUserId = Guid.NewGuid();

    // IDN-R05: valid Hindi name (हरि सिंह) passes validation
    [Fact]
    public async Task IDN_R05_ValidHindiName_PassesValidation()
    {
        var cmd = new UpdateProfileCommand(ValidUserId, "हरि सिंह", "hi", ValidCityId, 1u);
        var result = await _validator.ValidateAsync(cmd);
        result.IsValid.Should().BeTrue();
    }

    // IDN-R05: name with emoji fails validation
    [Fact]
    public async Task IDN_R05_NameWithEmoji_FailsValidation()
    {
        var cmd = new UpdateProfileCommand(ValidUserId, "Hari 😊", "hi", ValidCityId, 1u);
        var result = await _validator.ValidateAsync(cmd);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.ErrorCode == "COMMON_VALIDATION_FAILED");
    }

    // IDN-R05: name < 2 chars fails
    [Fact]
    public async Task IDN_R05_NameUnder2Chars_FailsValidation()
    {
        var cmd = new UpdateProfileCommand(ValidUserId, "H", "hi", ValidCityId, 1u);
        var result = await _validator.ValidateAsync(cmd);
        result.IsValid.Should().BeFalse();
    }

    // IDN-R05: name > 60 chars fails
    [Fact]
    public async Task IDN_R05_NameOver60Chars_FailsValidation()
    {
        var longName = new string('A', 61);
        var cmd = new UpdateProfileCommand(ValidUserId, longName, "hi", ValidCityId, 1u);
        var result = await _validator.ValidateAsync(cmd);
        result.IsValid.Should().BeFalse();
    }

    // IDN-R05: exactly 60 chars passes
    [Fact]
    public async Task IDN_R05_Name60Chars_PassesValidation()
    {
        var name60 = new string('A', 60);
        var cmd = new UpdateProfileCommand(ValidUserId, name60, "hi", ValidCityId, 1u);
        var result = await _validator.ValidateAsync(cmd);
        result.IsValid.Should().BeTrue();
    }

    // IDN-R05: exactly 2 chars passes
    [Fact]
    public async Task IDN_R05_Name2Chars_PassesValidation()
    {
        var cmd = new UpdateProfileCommand(ValidUserId, "Ab", "hi", ValidCityId, 1u);
        var result = await _validator.ValidateAsync(cmd);
        result.IsValid.Should().BeTrue();
    }

    // IDN-R05: invalid language fails
    [Fact]
    public async Task IDN_R05_InvalidLanguage_FailsValidation()
    {
        var cmd = new UpdateProfileCommand(ValidUserId, "Hari Singh", "fr", ValidCityId, 1u);
        var result = await _validator.ValidateAsync(cmd);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.ErrorCode == "COMMON_VALIDATION_FAILED");
    }

    // IDN-R05: English name passes
    [Fact]
    public async Task IDN_R05_ValidEnglishName_PassesValidation()
    {
        var cmd = new UpdateProfileCommand(ValidUserId, "Hari Singh", "en", ValidCityId, 1u);
        var result = await _validator.ValidateAsync(cmd);
        result.IsValid.Should().BeTrue();
    }

    // IDN-R05: name with . and ' passes
    [Fact]
    public async Task IDN_R05_NameWithDotAndApostrophe_PassesValidation()
    {
        var cmd = new UpdateProfileCommand(ValidUserId, "O'Brien Jr.", "en", ValidCityId, 1u);
        var result = await _validator.ValidateAsync(cmd);
        result.IsValid.Should().BeTrue();
    }
}
