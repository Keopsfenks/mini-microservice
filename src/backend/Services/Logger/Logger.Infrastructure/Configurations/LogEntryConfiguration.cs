using Logger.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logger.Infrastructure.Configurations;

/// <summary>
/// Entity Framework configuration for LogEntry entity
/// </summary>
public class LogEntryConfiguration : IEntityTypeConfiguration<LogEntry> {
    public void Configure(EntityTypeBuilder<LogEntry> builder) {
        builder.ToTable("LogEntries");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedNever();

        builder.Property(e => e.Level)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(e => e.Source)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(e => e.Message)
            .IsRequired()
            .HasMaxLength(2000);

        builder.Property(e => e.Exception)
            .HasMaxLength(5000);

        builder.Property(e => e.StackTrace)
            .HasMaxLength(10000);

        builder.Property(e => e.RequestPath)
            .HasMaxLength(500);

        builder.Property(e => e.RequestMethod)
            .HasMaxLength(10);

        builder.Property(e => e.UserAgent)
            .HasMaxLength(500);

        builder.Property(e => e.IpAddress)
            .HasMaxLength(45);

        builder.Property(e => e.UserId)
            .HasMaxLength(100);

        builder.Property(e => e.CorrelationId)
            .HasMaxLength(100);

        builder.Property(e => e.Properties)
            .HasColumnType("jsonb");

        builder.Property(e => e.Timestamp)
            .IsRequired();

        // Indexes
        builder.HasIndex(e => e.Timestamp)
            .HasDatabaseName("IX_LogEntries_Timestamp");

        builder.HasIndex(e => e.Level)
            .HasDatabaseName("IX_LogEntries_Level");

        builder.HasIndex(e => e.Source)
            .HasDatabaseName("IX_LogEntries_Source");

        builder.HasIndex(e => e.UserId)
            .HasDatabaseName("IX_LogEntries_UserId");

        builder.HasIndex(e => e.CorrelationId)
            .HasDatabaseName("IX_LogEntries_CorrelationId");

        builder.HasIndex(e => e.CreateAt)
            .HasDatabaseName("IX_LogEntries_CreateAt");

        // Composite indexes for common queries
        builder.HasIndex(e => new { e.Level, e.Source, e.Timestamp })
            .HasDatabaseName("IX_LogEntries_Level_Source_Timestamp");

        builder.HasIndex(e => new { e.Source, e.Timestamp })
            .HasDatabaseName("IX_LogEntries_Source_Timestamp");

        builder.HasIndex(e => new { e.UserId, e.Timestamp })
            .HasDatabaseName("IX_LogEntries_UserId_Timestamp");
    }
}