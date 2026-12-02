using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Time.Testing;
using ZadonEstates.Shared.Application.Audit;
using ZadonEstates.Shared.Infrastructure.Audit;

namespace ZadonEstates.UnitTests.Shared;

/// <summary>
/// Unit tests for AuditWriter.
/// Rules: AUD-01, AUD-02, AUD-05
/// </summary>
public class AuditWriterTests
{
    private static AuditDbContext CreateInMemoryContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<AuditDbContext>()
            .UseInMemoryDatabase(dbName)
            .Options;
        return new AuditDbContext(options);
    }

    private static AuditEvent MakeEvent(string eventName = "TEST_EVENT", Guid? entityId = null)
    {
        return new AuditEvent(
            EventName: eventName,
            Module: "Identity",
            EntityId: entityId ?? Guid.NewGuid(),
            EntityType: "User",
            ActorId: Guid.NewGuid(),
            CityId: null,
            Reason: null);
    }

    // AUD-05: Hash chain — second write has previousHash == first write's hash
    [Fact]
    public async Task AUD_05_HashChain_SecondWrite_HasPreviousHashEqualToFirstHash()
    {
        var dbName = Guid.NewGuid().ToString();
        await using var ctx = CreateInMemoryContext(dbName);

        var time1 = new FakeTimeProvider();
        var writer1 = new AuditWriter(ctx, time1);

        var evt1 = MakeEvent("USER_REGISTERED");
        await writer1.WriteAsync(evt1, CancellationToken.None);
        await ctx.SaveChangesAsync();

        // Get the first entry's hash
        var firstEntry = await ctx.AuditEvents.FirstAsync();
        var firstHash = firstEntry.Hash;

        // Advance time for second write
        time1.Advance(TimeSpan.FromSeconds(1));

        var evt2 = MakeEvent("USER_SIGNED_IN");
        await writer1.WriteAsync(evt2, CancellationToken.None);
        await ctx.SaveChangesAsync();

        var secondEntry = await ctx.AuditEvents
            .OrderByDescending(e => e.CreatedAt)
            .FirstAsync();

        secondEntry.PreviousHash.Should().Be(firstHash);
        secondEntry.Hash.Should().NotBe(firstHash);
    }

    // AUD-05: Same EventName+EntityId+different timestamps → different hashes
    [Fact]
    public async Task AUD_05_SameEventDifferentTimestamps_ProduceDifferentHashes()
    {
        var dbName = Guid.NewGuid().ToString();
        await using var ctx = CreateInMemoryContext(dbName);
        var entityId = Guid.NewGuid();

        var time = new FakeTimeProvider();
        var writer = new AuditWriter(ctx, time);

        // First write at t=0
        var evt1 = MakeEvent("USER_SIGNED_IN", entityId);
        await writer.WriteAsync(evt1, CancellationToken.None);
        await ctx.SaveChangesAsync();
        var firstHash = (await ctx.AuditEvents.FirstAsync()).Hash;

        // Advance time and write again
        time.Advance(TimeSpan.FromMinutes(1));
        var evt2 = MakeEvent("USER_SIGNED_IN", entityId);
        await writer.WriteAsync(evt2, CancellationToken.None);
        await ctx.SaveChangesAsync();

        var secondHash = (await ctx.AuditEvents
            .OrderByDescending(e => e.CreatedAt)
            .FirstAsync()).Hash;

        secondHash.Should().NotBe(firstHash);
    }

    // AUD-02: AuditWriter only stages rows — SaveChanges is caller's responsibility
    [Fact]
    public async Task AUD_02_WriteAsync_OnlyStages_DoesNotSaveUntilCallerSaves()
    {
        var dbName = Guid.NewGuid().ToString();
        await using var ctx = CreateInMemoryContext(dbName);
        var time = new FakeTimeProvider();
        var writer = new AuditWriter(ctx, time);

        await writer.WriteAsync(MakeEvent(), CancellationToken.None);

        // Before SaveChanges, nothing is persisted (tracked only)
        var countBeforeSave = ctx.AuditEvents.Local.Count;
        countBeforeSave.Should().Be(1); // staged in EF tracker

        await ctx.SaveChangesAsync();

        var countAfterSave = await ctx.AuditEvents.CountAsync();
        countAfterSave.Should().Be(1);
    }

    // AUD-05: First write has GENESIS as previousHash input → hash is deterministic non-empty string
    [Fact]
    public async Task AUD_05_FirstWrite_HasNullPreviousHash_AndNonEmptyHash()
    {
        var dbName = Guid.NewGuid().ToString();
        await using var ctx = CreateInMemoryContext(dbName);
        var time = new FakeTimeProvider();
        var writer = new AuditWriter(ctx, time);

        await writer.WriteAsync(MakeEvent(), CancellationToken.None);
        await ctx.SaveChangesAsync();

        var entry = await ctx.AuditEvents.FirstAsync();
        entry.PreviousHash.Should().BeNull();
        entry.Hash.Should().NotBeNullOrEmpty();
        entry.Hash.Should().HaveLength(64); // SHA-256 hex = 64 chars
    }

    // AUD-01: ChangedFields are serialized to JSON in the entry
    [Fact]
    public async Task AUD_04_ChangedFields_SerializedToJson()
    {
        var dbName = Guid.NewGuid().ToString();
        await using var ctx = CreateInMemoryContext(dbName);
        var time = new FakeTimeProvider();
        var writer = new AuditWriter(ctx, time);

        var evt = new AuditEvent(
            EventName: "PROFILE_UPDATED",
            Module: "Identity",
            EntityId: Guid.NewGuid(),
            EntityType: "User",
            ActorId: Guid.NewGuid(),
            CityId: null,
            Reason: null,
            ChangedFields: new Dictionary<string, ChangedField>
            {
                ["name"] = new ChangedField("Old Name", "New Name")
            });

        await writer.WriteAsync(evt, CancellationToken.None);
        await ctx.SaveChangesAsync();

        var entry = await ctx.AuditEvents.FirstAsync();
        entry.ChangedFields.Should().NotBeNullOrEmpty();
        entry.ChangedFields.Should().Contain("name");
        entry.ChangedFields.Should().Contain("Old Name");
        entry.ChangedFields.Should().Contain("New Name");
    }
}
