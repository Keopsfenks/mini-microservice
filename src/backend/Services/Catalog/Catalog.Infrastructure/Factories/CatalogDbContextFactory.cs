using Catalog.Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Catalog.Infrastructure.Factories;

/// <summary>
/// Design-time için CatalogDbContext factory
/// </summary>
public class CatalogDbContextFactory : IDesignTimeDbContextFactory<CatalogDbContext>
{
    public CatalogDbContext CreateDbContext(string[] args)
    {
        // Design-time için default bir userId kullan
        var defaultUserId = Guid.Parse("00000000-0000-0000-0000-000000000001");
        return new CatalogDbContext(defaultUserId);
    }
}
