using Auth.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Auth.Infrastructure.Configurations;

public class SessionConfiguration : IEntityTypeConfiguration<Session> {
    public void Configure(EntityTypeBuilder<Session> builder) {
        builder.HasKey(e => e.Id);
        
        builder.Property(e => e.AccessToken)
            .IsRequired()
            .HasMaxLength(2000);
            
        builder.Property(e => e.RefreshToken)
            .IsRequired()
            .HasMaxLength(500);
            
        builder.Property(e => e.AccessTokenExpiry)
            .IsRequired();
            
        builder.Property(e => e.RefreshTokenExpiry)
            .IsRequired();
            
        builder.Property(e => e.IsActive)
            .IsRequired()
            .HasDefaultValue(true);
            
        builder.Property(e => e.RevokedAt)
            .IsRequired(false);
            
        builder.Property(e => e.UserId)
            .IsRequired();

        // Indexes
        builder.HasIndex(e => e.RefreshToken)
            .IsUnique()
            .HasDatabaseName("IX_Sessions_RefreshToken");
            
        builder.HasIndex(e => e.UserId);
        builder.HasIndex(e => e.IsActive);
        builder.HasIndex(e => e.RefreshTokenExpiry);

        // Navigation Properties
        builder.HasOne(e => e.User)
            .WithMany(u => u.Sessions)
            .HasForeignKey(e => e.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.ToTable("Sessions");
    }
}