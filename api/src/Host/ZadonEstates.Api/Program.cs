using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using ZadonEstates.Api.Middleware;
using ZadonEstates.Modules.Admin.Infrastructure;
using ZadonEstates.Modules.Identity.Infrastructure;
using ZadonEstates.Modules.Leads.Infrastructure;
using ZadonEstates.Modules.Listings.Infrastructure;
using ZadonEstates.Modules.Notifications.Infrastructure;
using ZadonEstates.Modules.Search.Infrastructure;
using ZadonEstates.Modules.Verification.Infrastructure;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console(formatProvider: System.Globalization.CultureInfo.InvariantCulture)
    .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);
    builder.Host.UseSerilog((ctx, lc) => lc
        .ReadFrom.Configuration(ctx.Configuration)
        .Enrich.FromLogContext());

    // RFC 7807 Problem Details + exception handler (GEN-API-06)
    builder.Services.AddProblemDetails();
    builder.Services.AddExceptionHandler<ProblemDetailsExceptionHandler>();

    // TimeProvider — injected throughout; tests swap in FakeTimeProvider
    builder.Services.AddSingleton(TimeProvider.System);

    // Identity module (OTP, JWT, User, devices)
    builder.Services.AddIdentityModule(builder.Configuration);

    // Listings module (Sprint 2: LST-R01 to LST-R14)
    builder.Services.AddListingsModule(builder.Configuration);

    // Search module (Sprint 3: SRC-R01..R08, outbox + Meilisearch)
    builder.Services.AddSearchModule(builder.Configuration);

    // Leads module (Sprint 4: LDS-R01..R09)
    builder.Services.AddLeadsModule(builder.Configuration);

    // Verification module (Sprint 5: VER-R01..R10, KYC + RERA)
    builder.Services.AddVerificationModule(builder.Configuration);

    // Notifications module (Sprint 7: NTF-R01..R08, outbox worker + InApp)
    builder.Services.AddNotificationsModule(builder.Configuration);

    // Admin module (Sprint 8: ADM-R01..R07, master data, ILocalityFacade)
    builder.Services.AddAdminModule(builder.Configuration);

    // JWT Bearer authentication (GEN-SEC-03)
    var jwtSecret = builder.Configuration["Jwt:Secret"]
        ?? throw new InvalidOperationException("Jwt:Secret is not configured.");
    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(opt =>
        {
            opt.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
                ValidateIssuer = true,
                ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "zadon-estates",
                ValidateAudience = true,
                ValidAudience = builder.Configuration["Jwt:Audience"] ?? "zadon-estates-clients",
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero,
            };
        });

    builder.Services.AddAuthorization();
    builder.Services.AddControllers();
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(c =>
    {
        c.SwaggerDoc("v1", new() { Title = "Zadon Estates API", Version = "v1" });
        c.AddSecurityDefinition("Bearer", new()
        {
            Name = "Authorization",
            Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
            Scheme = "Bearer",
            BearerFormat = "JWT",
            In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        });
        c.AddSecurityRequirement(new()
        {
            {
                new() { Reference = new() { Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme, Id = "Bearer" } },
                []
            }
        });
    });

    var app = builder.Build();
    app.UseExceptionHandler();
    app.UseSerilogRequestLogging();
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }
    app.UseHttpsRedirection();
    app.UseAuthentication();
    app.UseAuthorization();
    app.MapControllers();
    app.MapGet("/health", () => Results.Ok(new { status = "healthy", service = "zadon-estates-api" }))
        .AllowAnonymous();
    await app.RunAsync();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    await Log.CloseAndFlushAsync();
}

// Make Program discoverable for WebApplicationFactory in integration tests
public partial class Program { }
