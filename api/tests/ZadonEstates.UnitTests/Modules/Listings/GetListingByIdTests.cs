using FluentAssertions;
using NSubstitute;
using ZadonEstates.Modules.Listings.Application.Abstractions;
using ZadonEstates.Modules.Listings.Application.Queries.GetListingById;
using ZadonEstates.Modules.Listings.Domain.Entities;
using ZadonEstates.Shared.Application.Exceptions;

namespace ZadonEstates.UnitTests.Modules.Listings;

/// <summary>
/// Unit tests for GetListingByIdQueryHandler.
/// GEN-API-09: non-active listings hidden from public.
/// GEN-SEC-04: signed photo URLs.
/// </summary>
public class GetListingByIdTests
{
    private readonly IListingRepository _listingRepo = Substitute.For<IListingRepository>();
    private readonly IPhotoRepository _photoRepo = Substitute.For<IPhotoRepository>();
    private readonly IPhotoStorageService _photoStorage = Substitute.For<IPhotoStorageService>();
    private static readonly DateTimeOffset Now = new(2026, 12, 1, 10, 0, 0, TimeSpan.Zero);

    private GetListingByIdQueryHandler CreateHandler()
    {
        return new GetListingByIdQueryHandler(_listingRepo, _photoRepo, _photoStorage);
    }

    private static Listing BuildActiveListing(Guid? ownerId = null)
    {
        var id = ownerId ?? Guid.NewGuid();
        var listing = Listing.Create(
            ownerId: id,
            cityId: Guid.NewGuid(),
            localityId: Guid.NewGuid(),
            landmarkId: null,
            type: ListingType.Plot,
            title: "Test Listing Title OK",
            description: new string('x', 50),
            priceInPaise: 100_00_00000L,
            areaSqM: 100m,
            origAreaValue: 100m,
            origUnit: AreaUnit.SqMetres,
            addressLine: null,
            reraNumber: null,
            now: Now);

        // Add 3 photos via domain method so PhotoCount >= 3
        listing.AddPhoto(Now);
        listing.AddPhoto(Now);
        listing.AddPhoto(Now);
        listing.SubmitForReview(Now);
        listing.Approve(Now);
        return listing;
    }

    private static Listing BuildInactiveListing(Guid? ownerId = null)
    {
        var listing = BuildActiveListing(ownerId);
        listing.Deactivate(Now);
        return listing;
    }

    private void SetupEmptyPhotos(Guid listingId)
    {
        _photoRepo.GetByListingAsync(listingId, Arg.Any<CancellationToken>())
            .Returns(Array.Empty<ListingPhoto>() as IReadOnlyList<ListingPhoto>);
    }

    // LST_GetById_ActiveListing_ReturnsDto
    [Fact]
    public async Task LST_GetById_ActiveListing_ReturnsDto()
    {
        // Arrange
        var listing = BuildActiveListing();
        _listingRepo.FindByIdAsync(listing.Id, Arg.Any<CancellationToken>()).Returns(listing);
        SetupEmptyPhotos(listing.Id);

        var handler = CreateHandler();

        // Act — anonymous user
        var dto = await handler.Handle(new GetListingByIdQuery(listing.Id, ActorId: null), CancellationToken.None);

        // Assert
        dto.Should().NotBeNull();
        dto.Id.Should().Be(listing.Id);
        dto.Status.Should().Be(ListingStatus.Active);
        dto.Title.Should().Be(listing.Title);
    }

    // LST_GetById_NonExistent_ThrowsNotFound
    [Fact]
    public async Task LST_GetById_NonExistent_ThrowsNotFound()
    {
        // Arrange
        var id = Guid.NewGuid();
        _listingRepo.FindByIdAsync(id, Arg.Any<CancellationToken>()).Returns((Listing?)null);

        // Act
        var act = async () => await CreateHandler().Handle(new GetListingByIdQuery(id, null), CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>();
    }

    // LST_GetById_InactiveListing_PublicActor_ThrowsNotFound (GEN-API-09)
    [Fact]
    public async Task LST_GetById_InactiveListing_PublicActor_ThrowsNotFound()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var listing = BuildInactiveListing(ownerId);
        _listingRepo.FindByIdAsync(listing.Id, Arg.Any<CancellationToken>()).Returns(listing);

        // Act — null ActorId = anonymous
        var act = async () => await CreateHandler().Handle(
            new GetListingByIdQuery(listing.Id, null), CancellationToken.None);

        // Assert — non-active hidden from public (GEN-API-09)
        await act.Should().ThrowAsync<NotFoundException>(
            "non-active listings must be hidden from unauthenticated users");
    }

    // LST_GetById_InactiveListing_OwnerActor_ReturnsDto
    [Fact]
    public async Task LST_GetById_InactiveListing_OwnerActor_ReturnsDto()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var listing = BuildInactiveListing(ownerId);
        _listingRepo.FindByIdAsync(listing.Id, Arg.Any<CancellationToken>()).Returns(listing);
        SetupEmptyPhotos(listing.Id);

        // Act — owner as actor
        var dto = await CreateHandler().Handle(
            new GetListingByIdQuery(listing.Id, ownerId), CancellationToken.None);

        // Assert
        dto.Should().NotBeNull();
        dto.Id.Should().Be(listing.Id);
        dto.Status.Should().Be(ListingStatus.Inactive);
    }
}
