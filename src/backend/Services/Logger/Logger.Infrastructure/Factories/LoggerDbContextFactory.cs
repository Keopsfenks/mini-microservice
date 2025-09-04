using Logger.Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Logger.Infrastructure.Factories;

/// <summary>
/// Design-time için LoggerDbContext factory
/// </summary>
public class LoggerDbContextFactory : IDesignTimeDbContextFactory<LoggerDbContext>
{
    public LoggerDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<LoggerDbContext>();
        
        // Design-time için default connection string
        optionsBuilder.UseNpgsql("Host=postgres;Database=loggerdb;Username=postgres_user;Password=postgres_pass123");

        return new LoggerDbContext(optionsBuilder.Options);
    }
}
