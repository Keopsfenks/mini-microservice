using System.Security.Claims;
using Logger.Domain.Abstractions;
using Logger.Domain.Database;
using Logger.Domain.Entities;
using Logger.Infrastructure.Configurations;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Logger.Infrastructure.Contexts;

public class LoggerDbContext : DbContext, IUnitOfWork {
    public LoggerDbContext(DbContextOptions<LoggerDbContext> options)
        : base(options) { }

    public DbSet<LogEntry>  LogEntries { get; set; }
    public DbSet<LogFilter> LogFilters { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder) {
        base.OnModelCreating(modelBuilder);

        // Apply entity configurations
        modelBuilder.ApplyConfiguration(new LogEntryConfiguration());
        modelBuilder.ApplyConfiguration(new LogFilterConfiguration());
    }

    #region SaveChangesAsync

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

    #endregion
}