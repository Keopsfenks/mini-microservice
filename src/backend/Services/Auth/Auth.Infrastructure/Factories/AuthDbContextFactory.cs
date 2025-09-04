using Auth.Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Auth.Infrastructure.Factories;

/// <summary>
/// Design-time için AuthDbContext factory
/// </summary>
public class AuthDbContextFactory : IDesignTimeDbContextFactory<AuthDbContext>
{
    public AuthDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AuthDbContext>();
        
        // Design-time için default connection string
        optionsBuilder.UseNpgsql("Host=postgres;Database=authdb;Username=postgres_user;Password=postgres_pass123");

        return new AuthDbContext(optionsBuilder.Options);
    }
}
