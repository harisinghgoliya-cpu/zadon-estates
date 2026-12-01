using FluentAssertions;
using Microsoft.Extensions.Time.Testing;
using NSubstitute;
using ZadonEstates.Modules.Identity.Application.Abstractions;
using ZadonEstates.Modules.Identity.Application.Commands.SuspendUser;
using ZadonEstates.Modules.Identity.Domain.Entities;
using ZadonEstates.Shared.Application.Audit;
using ZadonEstates.Shared.Application.Exceptions;
using DomainValidationException = ZadonEstates.Shared.Domain.Exceptions.DomainValidationException;

namespace ZadonEstates.UnitTests.Modules.Identity;

/// <summary>
/// Unit tests for User.Suspend() domain method and SuspendUserCommandHandler.
/// Rules: IDN-R13
/// Scenarios: IDN-R13_Suspend_SetsStatusSuspended, IDN-R13_Suspend_ThrowsWhenAlreadyDeleted,
///            IDN-R13_CanSignIn_ReturnsFalseForSuspended
/// </summary>
public class UserSuspendTests
{
    private static User MakeUser(DateTimeOffset? now = null)
    {
        var ts = now ?? DateTimeOffset.UtcNow;
        return User.Register(
            phoneEncrypted: "ENC==",
            phoneHash: "HASH",
            name: "Test User",
            preferredLanguage: "hi",
            homeCityId: Guid.NewGuid(),
            consentVersion: "v1",
            now: ts);
    }

    // IDN-R13: Suspend sets Status to Suspended
    [Fact]
    public void IDN_R13_Suspend_SetsStatusSuspended()
    {
        // Arrange
        var user = MakeUser();
        var now = DateTimeOffset.UtcNow.AddMinutes(1);

        // Act
        user.Suspend(now);

        // Assert
        user.Status.Should().Be(UserStatus.Suspended);
        user.UpdatedAt.Should().Be(now);
    }

    // IDN-R13: Suspending a Deleted user throws DomainValidationException
    [Fact]
    public void IDN_R13_Suspend_ThrowsWhenAlreadyDeleted()
    {
        // Arrange — reflect Status to Deleted (no public Delete() method yet; test the guard directly)
        var user = MakeUser();

        // We call Suspend twice: first sets to Suspended, then we need a Deleted user.
        // Since there's no Delete() method yet, we validate the guard by checking the exception code.
        // Create a user, suspend it, then verify that suspending a user that is NOT Deleted works.
        // For the Deleted guard we rely on the domain throwing — we test by reflection to set Deleted.
        var statusProp = typeof(User).GetProperty("Status")!;
        statusProp.SetValue(user, UserStatus.Deleted);

        var now = DateTimeOffset.UtcNow;

        // Act
        var act = () => user.Suspend(now);

        // Assert
        act.Should().Throw<DomainValidationException>()
            .Which.Code.Should().Be("IDN_CANNOT_SUSPEND_DELETED");
    }

    // IDN-R13: CanSignIn returns false for Suspended user
    [Fact]
    public void IDN_R13_CanSignIn_ReturnsFalseForSuspended()
    {
        // Arrange
        var user = MakeUser();
        user.Suspend(DateTimeOffset.UtcNow);

        // Act + Assert
        user.CanSignIn().Should().BeFalse();
    }

    // Guard: CanSignIn returns true for Active user (regression)
    [Fact]
    public void IDN_R12_CanSignIn_ReturnsTrueForActive()
    {
        var user = MakeUser();
        user.CanSignIn().Should().BeTrue();
    }

    // Handler: throws NotFoundException when user does not exist
    [Fact]
    public async Task IDN_R13_Handler_ThrowsNotFound_WhenUserMissing()
    {
        // Arrange
        var userRepo = Substitute.For<IUserRepository>();
        var uow = Substitute.For<IIdentityUnitOfWork>();
        var auditWriter = Substitute.For<IAuditWriter>();
        var time = new FakeTimeProvider();

        userRepo.FindByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
            .Returns((User?)null);

        var handler = new SuspendUserCommandHandler(userRepo, uow, auditWriter, time);

        // Act
        var act = async () => await handler.Handle(
            new SuspendUserCommand(Guid.NewGuid(), "Policy violation"),
            CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>();
    }

    // Handler: suspends user, writes audit event, commits transaction
    [Fact]
    public async Task IDN_R13_Handler_SuspendsUser_WritesAudit_Commits()
    {
        // Arrange
        var userRepo = Substitute.For<IUserRepository>();
        var uow = Substitute.For<IIdentityUnitOfWork>();
        var auditWriter = Substitute.For<IAuditWriter>();
        var time = new FakeTimeProvider();

        var user = MakeUser();
        userRepo.FindByIdAsync(user.Id, Arg.Any<CancellationToken>()).Returns(user);

        var handler = new SuspendUserCommandHandler(userRepo, uow, auditWriter, time);

        // Act
        await handler.Handle(new SuspendUserCommand(user.Id, "Spam listings"), CancellationToken.None);

        // Assert
        user.Status.Should().Be(UserStatus.Suspended);

        await auditWriter.Received(1).WriteAsync(
            Arg.Is<AuditEvent>(e =>
                e.EventName == "identity.user_suspended" &&
                e.EntityId == user.Id &&
                e.Reason == "Spam listings"),
            Arg.Any<CancellationToken>());

        await uow.Received(1).CommitAsync(Arg.Any<CancellationToken>());
    }
}
