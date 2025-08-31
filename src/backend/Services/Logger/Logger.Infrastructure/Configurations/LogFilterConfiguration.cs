using Logger.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logger.Infrastructure.Configurations;

/// <summary>
/// Entity Framework configuration for LogFilter entity
/// </summary>
public class LogFilterConfiguration : IEntityTypeConfiguration<LogFilter> {
    public void Configure(EntityTypeBuilder<LogFilter> builder) {
        builder.ToTable("LogFilters");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedNever();

        builder.Property(e => e.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(e => e.Description)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(e => e.LevelFilter)
            .HasMaxLength(50);

        builder.Property(e => e.SourceFilter)
            .HasMaxLength(50);

        builder.Property(e => e.MessageFilter)
            .HasMaxLength(200);

        builder.Property(e => e.UserId)
            .HasMaxLength(100);

        builder.Property(e => e.IsDefault)
            .IsRequired()
            .HasDefaultValue(false);

        // Indexes
        builder.HasIndex(e => e.UserId)
            .HasDatabaseName("IX_LogFilters_UserId");

        builder.HasIndex(e => e.IsDefault)
            .HasDatabaseName("IX_LogFilters_IsDefault");

        builder.HasIndex(e => e.Name)
            .HasDatabaseName("IX_LogFilters_Name");

        builder.HasIndex(e => e.CreateAt)
            .HasDatabaseName("IX_LogFilters_CreateAt");

        // Composite indexes for common queries
        builder.HasIndex(e => new { e.UserId, e.IsDefault })
            .HasDatabaseName("IX_LogFilters_UserId_IsDefault");

        builder.HasIndex(e => new { e.UserId, e.Name })
            .HasDatabaseName("IX_LogFilters_UserId_Name")
            .IsUnique();
    }
}