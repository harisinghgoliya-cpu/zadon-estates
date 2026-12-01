// appsettings keys required by this module:
//   "Verification:EncryptionKey"              — 32-byte base64 AES-256 key for PAN/DigiLocker encryption (VER-R02, VER-R03)
//   "Verification:Storage:ConnectionString"   — Azure Blob connection string (dev: use Azurite / empty for mock)
//   "Verification:Storage:ContainerName"      — private blob container for KYC documents (VER-R07)
//   "ConnectionStrings:DefaultConnection"     — shared Postgres connection string (GEN-ARC-03)

using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ZadonEstates.Modules.Verification.Application.Abstractions;
using ZadonEstates.Modules.Verification.Application.Commands.SubmitKyc;
using ZadonEstates.Modules.Verification.Infrastructure.Persistence;
using ZadonEstates.Modules.Verification.Infrastructure.Persistence.Repositories;
using ZadonEstates.Modules.Verification.Infrastructure.Services;
using ZadonEstates.Shared.Application.Audit;
using ZadonEstates.Shared.Application.Behaviours;
using ZadonEstates.Shared.Application.Outbox;
using ZadonEstates.Shared.Infrastructure.Audit;
using ZadonEstates.Shared.Infrastructure.Outbox;

namespace ZadonEstates.Modules.Verification.Infrastructure;

public static class VerificationModule
{
    public static IServiceCollection AddVerificationModule(this IServiceCollection services, IConfiguration config)
    {
        // EF Core — verification schema (GEN-ARC-03)
        services.AddDbContext<VerificationDbContext>(opt =>
            opt.UseNpgsql(
                config.GetConnectionString("DefaultConnection"),
                npg => npg.MigrationsHistoryTable("__efmigrations_verification", "verification")));

        // EF Core — audit schema (AUD-01, AUD-06)
        services.AddDbContext<AuditDbContext>(opt =>
            opt.UseNpgsql(config.GetConnectionString("DefaultConnection")));

        // EF Core — shared outbox schema (GEN-ARC-07)
        services.AddDbContext<OutboxDbContext>(opt =>
            opt.UseNpgsql(
                config.GetConnectionString("DefaultConnection"),
                npg => npg.MigrationsHistoryTable("__efmigrations_outbox", "outbox")));

        // Repositories
        services.AddScoped<IKycRepository, KycRepository>();

        // Unit of work — coordinates VerificationDbContext + AuditDbContext + OutboxDbContext (AUD-06, GEN-ARC-07)
        services.AddScoped<IVerificationUnitOfWork, VerificationUnitOfWork>();

        // Audit writer (AUD-01, AUD-05)
        services.AddScoped<IAuditWriter, AuditWriter>();

        // Outbox writer — stages events into shared outbox within same transaction (GEN-ARC-07)
        services.AddScoped<IOutboxWriter, OutboxWriter>();

        // Crypto — AES-256 column-level encryption for PAN/DigiLocker (VER-R02, VER-R03)
        services.AddScoped<IDocumentCryptoService, AesDocumentCryptoService>();

        // Document storage — mock for dev; replace with Azure Blob implementation in production (VER-R07)
        services.AddScoped<IDocumentStorageService, MockDocumentStorageService>();

        // Verification facade — exposed to other modules (VER-R04, VER-R05)
        services.AddScoped<IVerificationFacade, VerificationFacade>();

        // MediatR handlers from the Application layer assembly
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(SubmitKycCommand).Assembly));

        // FluentValidation validators from the Application layer
        services.AddValidatorsFromAssembly(typeof(SubmitKycCommandValidator).Assembly);

        // Validation pipeline behaviour (runs validators before every handler)
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationPipelineBehaviour<,>));

        return services;
    }
}
