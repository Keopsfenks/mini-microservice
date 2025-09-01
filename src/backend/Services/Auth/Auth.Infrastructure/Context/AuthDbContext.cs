using System.Security.Claims;
using Auth.Domain.Abstractions;
using Auth.Domain.Databases;
using Auth.Domain.Entities;
using Auth.Infrastructure.Configurations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Auth.Infrastructure.Context;

/// <summary>
/// Ana veritabanı bağlamını temsil eder.
/// </summary>
public sealed class AuthDbContext : IdentityDbContext<User, Role, Guid>, IUnitOfWork {
    public AuthDbContext(DbContextOptions<AuthDbContext> options)
        : base(options) { }


    #region Models

    public DbSet<Session>  Sessions  { get; set; } = null!;
    public DbSet<Policy>   Policies  { get; set; } = null!;
    public DbSet<UserRole> UserRoles { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder) {
        base.OnModelCreating(modelBuilder);

        // Ignore default Identity tables we don't need
        modelBuilder.Ignore<IdentityUserClaim<Guid>>();
        modelBuilder.Ignore<IdentityRoleClaim<Guid>>();
        modelBuilder.Ignore<IdentityUserToken<Guid>>();
        modelBuilder.Ignore<IdentityUserLogin<Guid>>();
        modelBuilder.Ignore<IdentityUserRole<Guid>>();

        // Apply all configurations
        modelBuilder.ApplyConfiguration(new PolicyConfiguration());
        modelBuilder.ApplyConfiguration(new UserRoleConfiguration());
        modelBuilder.ApplyConfiguration(new SessionConfiguration());
    }

    #endregion


    #region SaveChanges

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) {
        var entries = ChangeTracker.Entries<Entity>();

        HttpContextAccessor httpContextAccessor = new();
        string? userIdString =
            httpContextAccessor
                .HttpContext!
                .User
                .Claims
                .First(p => p.Type == ClaimTypes.NameIdentifier)!
                .Value;

        Guid userId = Guid.Parse(userIdString);


        foreach (var entry in entries) {
            if (entry.State == EntityState.Added) {
                entry.Property(p => p.CreateAt)
                    .CurrentValue = DateTimeOffset.UtcNow;
                entry.Property(p => p.CreateUserId)
                    .CurrentValue = userId;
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