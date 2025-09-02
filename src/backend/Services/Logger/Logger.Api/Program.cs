using Logger.Api.Installers;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddInternalServices(builder.Configuration);
builder.Services.AddExternalServices();
builder.Services.AddSerilogConfiguration(builder.Configuration);
builder.Host.UseSerilog();

var app = builder.Build();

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