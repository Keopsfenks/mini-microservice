using Logger.Api.Installers;
using Logger.Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddInternalServices(builder.Configuration);
builder.Services.AddExternalServices();
builder.Services.AddSerilogConfiguration(builder.Configuration);
builder.Host.UseSerilog();

var app = builder.Build();

// Database migration
using (var scope = app.Services.CreateScope())
{
    try
    {
        // Run database migrations
        var context = scope.ServiceProvider.GetRequiredService<LoggerDbContext>();
        await context.Database.MigrateAsync();
        Log.Information("Database migrations completed successfully for Logger service");
    }
    catch (Exception ex)
    {
        Log.Error(ex, "An error occurred while migrating the database for Logger service");
        throw;
    }
}

// Add middlewares
app.AddMiddlewares();

try {
    Log.Information("Starting Logger API");
    app.Run();
} catch (Exception ex) {
    Log.Fatal(ex, "Logger API terminated unexpectedly");
} finally {
    Log.CloseAndFlush();
}