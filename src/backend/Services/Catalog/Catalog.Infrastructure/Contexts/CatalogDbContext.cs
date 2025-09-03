using System.Security.Claims;
using Catalog.Domain.Abstractions;
using Catalog.Domain.Database;
using Catalog.Domain.Entities;
using Catalog.Infrastructure.Configurations;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Infrastructure.Contexts;

/// <summary>
/// Ana veritabanı bağlamını temsil eder.
/// </summary>
public sealed class CatalogDbContext : DbContext, IUnitOfWork {
    public CatalogDbContext(DbContextOptions options)
        : base(options) { }


    #region Models

    public DbSet<Category> Categories { get; set; }
    public DbSet<Product>  Products   { get; set; }

    #endregion

    #region ModelCreating

    protected override void OnModelCreating(ModelBuilder modelBuilder) {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfiguration(new CategoryConfiguration());
        modelBuilder.ApplyConfiguration(new ProductConfiguration());
    }

    #endregion


    #region SaveChanges

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) {
        var entries = ChangeTracker.Entries<Entity>();

        HttpContextAccessor httpContextAccessor = new();
        Guid                userId              = Guid.Empty;
        string?             userName            = string.Empty;
        try {
            string? userIdString =
                httpContextAccessor
                    .HttpContext!
                    .User
                    .Claims
                    .First(p => p.Type == ClaimTypes.NameIdentifier)!
                    .Value;

            userId = Guid.Parse(userIdString);

            userName = httpContextAccessor
                .HttpContext!
                .User
                .Claims
                .FirstOrDefault(p => p.Type == ClaimTypes.GivenName)?
                .Value;

            if (string.IsNullOrEmpty(userName)) {
                userName = "System";
            }
        }
        catch (Exception e) {
            // Loglama yapılabilir
            userId   = Guid.Empty;
            userName = "System";
        }

        foreach (var entry in entries) {
            if (entry.State == EntityState.Added) {
                entry.Property(p => p.CreateAt)
                    .CurrentValue = DateTimeOffset.UtcNow;
                entry.Property(p => p.CreateUserId)
                    .CurrentValue = userId;
                entry.Property(p => p.CreateUserName)
                    .CurrentValue = userName;
            }

            if (entry.State == EntityState.Modified) {
                if (entry.Property(p => p.IsDeleted).CurrentValue == true) {
                    entry.Property(p => p.DeleteAt)
                        .CurrentValue = DateTimeOffset.UtcNow;
                    entry.Property(p => p.DeleteUserId)
                        .CurrentValue = userId;
                }
                else {
                    entry.Property(p => p.UpdateAt)
                        .CurrentValue = DateTimeOffset.UtcNow;
                    entry.Property(p => p.UpdateUserId)
                        .CurrentValue = userId;
                    entry.Property(p => p.UpdateUserName)
                        .CurrentValue = userName;
                }
            }

            if (entry.State == EntityState.Deleted) {
                throw new ArgumentException("Database deletion is not allowed. Use the IsDeleted property instead.");
            }
        }

        var allEntries = ChangeTracker.Entries();
        foreach (var entry in allEntries) {
            foreach (var property in entry.Properties) {
                if (property.CurrentValue is DateTimeOffset dateTimeOffset && dateTimeOffset.Offset != TimeSpan.Zero) {
                    property.CurrentValue = dateTimeOffset.ToUniversalTime();
                }
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }

    public Task<int> AdminSaveChangesAsync(CancellationToken cancellationToken = default) {
        return base.SaveChangesAsync(cancellationToken);
    }

    #endregion
}