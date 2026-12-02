using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Time.Testing;
using Testcontainers.PostgreSql;
using ZadonEstates.Modules.Identity.Application.Abstractions;
using ZadonEstates.Modules.Identity.Infrastructure.Persistence;

namespace ZadonEstates.IntegrationTests.Infrastructure;

/// <summary>
/// WebApplicationFactory for integration tests.
/// - Uses Testcontainers for a real Postgres instance
/// - Swaps TimeProvider with FakeTimeProvider (TST-05: deterministic clock)
/// - Swaps ISmsService with TestSmsCaptureService (captures OTPs for assertion)
/// - Runs EF Core migrations on start
/// </summary>
public sealed class ZadonEstatesWebFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder()
        .WithImage("postgres:16-alpine")
        .Build();

    public FakeTimeProvider FakeTime { get; } = new();
    public TestSmsCaptureService SmsCapture { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Test");

        builder.ConfigureServices(services =>
        {
            // Replace TimeProvider with FakeTimeProvider (TST-05)
            services.RemoveAll<TimeProvider>();
            services.AddSingleton<TimeProvider>(FakeTime);
            services.AddSingleton(FakeTime);

            // Replace ISmsService with test double that captures OTPs
            services.RemoveAll<ISmsService>();
            services.AddSingleton<ISmsService>(SmsCapture);
            services.AddSingleton<ITestSmsCapture>(SmsCapture);
            services.AddSingleton(SmsCapture);

            // Replace IdentityDbContext with Testcontainer Postgres
            services.RemoveAll<DbContextOptions<IdentityDbContext>>();
            services.AddDbContext<IdentityDbContext>(opt =>
                opt.UseNpgsql(_postgres.GetConnectionString(),
                    npg => npg.MigrationsHistoryTable("__efmigrations_identity", "identity")));
        });

        // Override Jwt:Secret for tests
        builder.UseSetting("Jwt:Secret", "test-secret-key-must-be-at-least-32-chars-long!!");
        builder.UseSetting("Encryption:PhoneKey", Convert.ToBase64String(new byte[32]));
    }

    public async Task InitializeAsync()
    {
        await _postgres.StartAsync();

        // Run migrations using the test-scoped service provider
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<IdentityDbContext>();
        await db.Database.MigrateAsync();
    }

    public new async Task DisposeAsync()
    {
        await _postgres.DisposeAsync();
        await base.DisposeAsync();
    }
}
