using Auth.Api.Installers;
using Auth.Api.Modules;
using Auth.Infrastructure.Services;
using Auth.Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()  // Konsola log yaz
    .WriteTo.File("logs/catalog-.log", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

builder.Services.AddHttpContextAccessor();

var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production";

builder.Configuration
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json",                optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{environment}.json", optional: true,  reloadOnChange: true)
    .AddEnvironmentVariables();

builder.Services.AddInternalServices(builder.Configuration);

builder.Services.AddExternalServices();

var app = builder.Build();

// Serilog ile loglama
app.Lifetime.ApplicationStarted.Register(() => Log.Information("Uygulama Başlatıldı"));
app.Lifetime.ApplicationStarted.Register(() => Log.Information("Çalışma Ortamı: {Environment}", environment));
app.Lifetime.ApplicationStopped.Register(() => Log.Information("Uygulama Durduruldu"));

app.UseSerilogRequestLogging();

// Database migration and seed
using (var scope = app.Services.CreateScope())
{
    try
    {
        // Run database migrations
        var context = scope.ServiceProvider.GetRequiredService<AuthDbContext>();
        await context.Database.MigrateAsync();
        Log.Information("Database migrations completed successfully for Auth service");

        // Seed roles and policies
        var seeder = scope.ServiceProvider.GetRequiredService<IRoleAndPolicySeeder>();
        await seeder.SeedAsync();
        Log.Information("Seed data completed successfully for Auth service");
    }
    catch (Exception ex)
    {
        Log.Error(ex, "An error occurred while migrating or seeding the database for Auth service");
        throw;
    }
}

app.MapOpenApi();

app.MapScalarApiReference();

app.AddMiddlewares();

// Authentication ve Authorization middleware'lerini ekle
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers().RequireRateLimiting("fixed").RequireAuthorization();

app.RegisterRoutes();

app.Run();

Log.CloseAndFlush();