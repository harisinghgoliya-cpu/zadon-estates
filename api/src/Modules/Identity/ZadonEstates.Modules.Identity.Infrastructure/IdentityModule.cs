using FirebaseAdmin;
using FluentValidation;
using Google.Apis.Auth.OAuth2;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ZadonEstates.Modules.Identity.Application.Abstractions;
using ZadonEstates.Modules.Identity.Application.Commands.RequestOtp;
using ZadonEstates.Modules.Identity.Infrastructure.Persistence;
using ZadonEstates.Modules.Identity.Infrastructure.Persistence.Repositories;
using ZadonEstates.Modules.Identity.Infrastructure.Services;
using ZadonEstates.Shared.Application.Audit;
using ZadonEstates.Shared.Application.Behaviours;
using ZadonEstates.Shared.Infrastructure.Audit;

namespace ZadonEstates.Modules.Identity.Infrastructure;

public static class IdentityModule
{
    public static IServiceCollection AddIdentityModule(this IServiceCollection services, IConfiguration config)
    {
        // EF Core — identity schema (GEN-ARC-03)
        services.AddDbContext<IdentityDbContext>(opt =>
            opt.UseNpgsql(
                config.GetConnectionString("DefaultConnection"),
                npg => npg.MigrationsHistoryTable("__efmigrations_identity", "identity")));

        // EF Core — audit schema (AUD-01, AUD-06)
        services.AddDbContext<AuditDbContext>(opt =>
            opt.UseNpgsql(config.GetConnectionString("DefaultConnection")));

        // Repositories
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IOtpRepository, OtpRepository>();

        // Unit of work — coordinates IdentityDbContext + AuditDbContext in one transaction (AUD-06)
        services.AddScoped<IIdentityUnitOfWork, IdentityUnitOfWork>();

        // Audit writer (AUD-01, AUD-05: hash-chained, same-transaction)
        services.AddScoped<IAuditWriter, AuditWriter>();

        // Services — ISmsSender: provider selected from config (GEN-ARC-08, GEN-SEC-01)
        var smsProvider = config["Sms:Provider"] ?? "Console";
        if (smsProvider == "Msg91")
        {
            services.AddHttpClient<ISmsSender, Msg91SmsService>();
        }
        else
        {
            services.AddScoped<ISmsSender, ConsoleSmsService>();
        }

        services.AddScoped<ISmsService, MockSmsService>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IPhoneCryptoService, PhoneCryptoService>();

        // Firebase Phone Auth token verifier — provider selected from config (IDN-R14).
        // "Admin" (production): verify tokens via the Firebase Admin SDK using service-account creds.
        // "Dev" (default, local): accept "dev:+91XXXXXXXXXX" tokens so E2E runs without real Firebase.
        var firebaseProvider = config["Firebase:Provider"] ?? "Dev";
        if (string.Equals(firebaseProvider, "Admin", StringComparison.OrdinalIgnoreCase))
        {
            // Initialise FirebaseApp once (singleton) from service-account credentials.
            var serviceAccountJson = config["Firebase:ServiceAccountJson"];
            var serviceAccountPath = config["Firebase:ServiceAccountPath"];
            var googleCredential = !string.IsNullOrWhiteSpace(serviceAccountJson)
                ? CredentialFactory.FromJson<ServiceAccountCredential>(serviceAccountJson).ToGoogleCredential()
                : CredentialFactory.FromFile<ServiceAccountCredential>(serviceAccountPath).ToGoogleCredential();

            var firebaseApp = FirebaseApp.DefaultInstance
                ?? FirebaseApp.Create(new AppOptions
                {
                    Credential = googleCredential,
                    ProjectId = config["Firebase:ProjectId"],
                });

            services.AddSingleton(firebaseApp);
            services.AddSingleton<IFirebaseTokenVerifier, FirebaseAdminTokenVerifier>();
        }
        else
        {
            services.AddScoped<IFirebaseTokenVerifier, DevFirebaseTokenVerifier>();
        }

        // MediatR handlers from the Application layer assembly
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(RequestOtpCommand).Assembly));

        // FluentValidation validators from the Application layer
        services.AddValidatorsFromAssembly(typeof(RequestOtpCommandValidator).Assembly);

        // Validation pipeline behaviour (runs validators before every handler)
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationPipelineBehaviour<,>));

        return services;
    }
}
