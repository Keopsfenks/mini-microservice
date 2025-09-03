using Catalog.Api.Installers;
using Catalog.Api.Modules;
using Catalog.Application.Interfaces;
using Catalog.Infrastructure.Contexts;
using Catalog.Infrastructure.Logging;
using Catalog.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Önce servisleri kaydet
builder.Services.AddInternalServices(builder.Configuration);
builder.Services.AddExternalServices();

// ServiceProvider'ı al
var serviceProvider   = builder.Services.BuildServiceProvider();
var logEventPublisher = serviceProvider.GetRequiredService<ILogEventPublisher>();

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("logs/catalog-.log", rollingInterval: RollingInterval.Day)
    .WriteTo.RabbitMq(logEventPublisher)
    .CreateLogger();

builder.Host.UseSerilog();

builder.Services.AddHttpContextAccessor();

var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production";

builder.Configuration
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json",                optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{environment}.json", optional: true,  reloadOnChange: true)
    .AddEnvironmentVariables();


var app = builder.Build();

// Serilog ile loglama
app.Lifetime.ApplicationStarted.Register(() => Log.Information("Uygulama Başlatıldı"));
app.Lifetime.ApplicationStarted.Register(() => Log.Information("Çalışma Ortamı: {Environment}", environment));
app.Lifetime.ApplicationStopped.Register(() => Log.Information("Uygulama Durduruldu"));

app.UseSerilogRequestLogging();

// Database migration and seed
using (var scope = app.Services.CreateScope()) {
    try {
        // Run database migrations
        var context = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();
        await context.Database.MigrateAsync();
        Log.Information("Database migrations completed successfully for Catalog service");

        // Seed catalog data
        var seeder = scope.ServiceProvider.GetRequiredService<ICatalogSeedData>();
        await seeder.SeedAsync();
        Log.Information("Seed data completed successfully for Catalog service");
    }
    catch (Exception ex) {
        Log.Error(ex, "An error occurred while migrating or seeding the database for Catalog service");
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