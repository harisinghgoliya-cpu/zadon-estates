using System.Globalization;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;
using NSubstitute;
using ZadonEstates.Modules.Listings.Application.Abstractions;
using ZadonEstates.Modules.Listings.Application.Commands.CreateListing;
using ZadonEstates.Modules.Listings.Domain.Entities;
using ZadonEstates.Shared.Application.Audit;
using DomainValidationException = ZadonEstates.Shared.Domain.Exceptions.DomainValidationException;

namespace ZadonEstates.UnitTests.Modules.Listings.Handlers;

/// <summary>
/// Handler tests for CreateListingCommandHandler.
/// LST-T01: valid create → Draft, LISTING_CREATED audit written.
/// LST-R09: owner exceeds max active count → exception.
/// </summary>
public class CreateListingHandlerTests
{
    private readonly IListingRepository _listingRepo = Substitute.For<IListingRepository>();
    private readonly IListingsUnitOfWork _uow = Substitute.For<IListingsUnitOfWork>();
    private readonly IAuditWriter _auditWriter = Substitute.For<IAuditWriter>();
    private readonly FakeTimeProvider _time = new();

    private static readonly DateTimeOffset Now = new(2026, 12, 1, 10, 0, 0, TimeSpan.Zero);

    private CreateListingCommandHandler CreateHandler(int maxActive = 5)
    {
        _time.SetUtcNow(Now);

        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Listings:MaxActiveListings:Default"] = maxActive.ToString(CultureInfo.InvariantCulture),
            })
            .Build();

        return new CreateListingCommandHandler(
            _listingRepo,
            _uow,
            _auditWriter,
            config,
            _time,
            NullLogger<CreateListingCommandHandler>.Instance);
    }

    private static CreateListingCommand ValidCommand(Guid? ownerId = null)
    {
        return new CreateListingCommand(
            OwnerId: ownerId ?? Guid.NewGuid(),
            CityId: Guid.NewGuid(),
            LocalityId: Guid.NewGuid(),
            LandmarkId: null,
            Type: ListingType.Plot,
            Title: "Valid Listing Title Here",
            Description: new string('x', 50),
            PriceInPaise: 500_00_00000L,
            OriginalAreaValue: 100m,
            OriginalAreaUnit: AreaUnit.SqMetres,
            AreaInSqMetres: 100m,
            AddressLine: null,
            ReraNumber: null);
    }

    // LST-T01: valid create → listing is added, audit LISTING_CREATED written, returns a Guid
    [Fact]
    public async Task LST_T01_ValidCreate_CreatesDraftListing_WritesListingCreatedAudit()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var cmd = ValidCommand(ownerId);
        _listingRepo.CountActiveByOwnerAsync(ownerId, Arg.Any<CancellationToken>()).Returns(0);

        Listing? captured = null;
        await _listingRepo.AddAsync(Arg.Do<Listing>(l => captured = l), Arg.Any<CancellationToken>());

        var handler = CreateHandler();

        // Act
        var id = await handler.Handle(cmd, CancellationToken.None);

        // Assert
        id.Should().NotBeEmpty();

        // Listing is in Draft, owned by correct user
        captured.Should().NotBeNull();
        captured!.Status.Should().Be(ListingStatus.Draft);
        captured.OwnerId.Should().Be(ownerId);
        captured.Title.Should().Be(cmd.Title);
        captured.PriceInPaise.Should().Be(cmd.PriceInPaise);
        captured.PhotoCount.Should().Be(0);

        // Audit event LISTING_CREATED must be written (AUD-01)
        await _auditWriter.Received(1).WriteAsync(
            Arg.Is<AuditEvent>(e =>
                e.EventName == "LISTING_CREATED" &&
                e.Module == "Listings" &&
                e.ActorId == ownerId),
            Arg.Any<CancellationToken>());

        // UoW must be committed
        await _uow.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    // LST-R09: when active count >= limit → DomainValidationException LST_ACTIVE_LIMIT_REACHED
    [Fact]
    public async Task LST_R09_OwnerAtMaxActiveLimit_ThrowsLimitReachedException()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var cmd = ValidCommand(ownerId);
        _listingRepo.CountActiveByOwnerAsync(ownerId, Arg.Any<CancellationToken>()).Returns(5); // = limit

        var handler = CreateHandler(maxActive: 5);

        // Act
        var act = async () => await handler.Handle(cmd, CancellationToken.None);

        // Assert
        var ex = await act.Should().ThrowAsync<DomainValidationException>();
        ex.Which.Code.Should().Be("LST_ACTIVE_LIMIT_REACHED");

        // Should NOT save
        await _uow.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    // LST-R09: when active count < limit → succeeds
    [Fact]
    public async Task LST_R09_OwnerBelowMaxActiveLimit_Succeeds()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var cmd = ValidCommand(ownerId);
        _listingRepo.CountActiveByOwnerAsync(ownerId, Arg.Any<CancellationToken>()).Returns(4); // below limit 5

        var handler = CreateHandler(maxActive: 5);

        // Act
        var id = await handler.Handle(cmd, CancellationToken.None);

        // Assert
        id.Should().NotBeEmpty();
    }

    // Config-driven limit: custom limit of 50 (Agent role scenario)
    [Fact]
    public async Task LST_R09_CustomLimitOf50_AtCount50_ThrowsLimitReachedException()
    {
        var ownerId = Guid.NewGuid();
        var cmd = ValidCommand(ownerId);
        _listingRepo.CountActiveByOwnerAsync(ownerId, Arg.Any<CancellationToken>()).Returns(50);

        var handler = CreateHandler(maxActive: 50);

        var act = async () => await handler.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<DomainValidationException>()
            .Where(e => e.Code == "LST_ACTIVE_LIMIT_REACHED");
    }
}
