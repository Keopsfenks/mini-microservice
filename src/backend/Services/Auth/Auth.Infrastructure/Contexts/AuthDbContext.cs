using System.Security.Claims;
using Auth.Domain.Abstractions;
using Auth.Domain.Database;
using Auth.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Auth.Infrastructure.Contexts;

/// <summary>
/// Ana veritabanı bağlamını temsil eder.
/// </summary>
public sealed class AuthDbContext : IdentityDbContext<User, Role, Guid>, IUnitOfWork {
    public AuthDbContext(DbContextOptions options)
        : base(options) { }

    public DbSet<Session> Sessions { get; set; } = default!;

    #region ModelCreating

    protected override void OnModelCreating(ModelBuilder modelBuilder) {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Session>(entity => {
                                         entity.HasKey(s => s.Id);
                                         entity.Property(s => s.RefreshToken).IsRequired().HasMaxLength(512);
                                         entity.Property(s => s.IpAddress).HasMaxLength(45);
                                         entity.Property(s => s.UserAgent).HasMaxLength(1000);
                                         entity.Property(s => s.RevokedReason).HasMaxLength(500);

                                         entity.HasOne(s => s.User)
                                             .WithMany(u => u.Sessions)
                                             .HasForeignKey(s => s.UserId)
                                             .OnDelete(DeleteBehavior.Cascade);

                                         entity.HasIndex(s => s.RefreshToken).IsUnique();
                                         entity.HasIndex(s => s.UserId);
                                         entity.HasIndex(s => new { s.UserId, s.IsRevoked });
                                     });
    }

    #endregion


    #region SaveChanges

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) {
        var entries = ChangeTracker.Entries<Entity>();

        foreach (var entry in entries) {
            if (entry.State == EntityState.Added) {
                entry.Property(p => p.CreateAt)
                    .CurrentValue = DateTimeOffset.UtcNow;
            }

            if (entry.State == EntityState.Modified) {
                if (entry.Property(p => p.IsDeleted).CurrentValue == true) {
                    entry.Property(p => p.DeleteAt)
                        .CurrentValue = DateTimeOffset.UtcNow;
                }
                else {
                    entry.Property(p => p.UpdateAt)
                        .CurrentValue = DateTimeOffset.UtcNow;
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