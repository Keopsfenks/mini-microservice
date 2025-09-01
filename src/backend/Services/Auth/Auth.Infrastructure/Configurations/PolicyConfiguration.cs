using Auth.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Auth.Infrastructure.Configurations;

public class PolicyConfiguration : IEntityTypeConfiguration<Policy> {
    public void Configure(EntityTypeBuilder<Policy> builder) {
        builder.HasKey(e => e.Id);
        
        builder.Property(e => e.Name)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(e => e.Resource)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(e => e.Action)
            .IsRequired()
            .HasMaxLength(50);
            
        builder.Property(e => e.RoleId)
            .IsRequired();

        // Indexes
        builder.HasIndex(e => new { e.RoleId, e.Name })
            .IsUnique()
            .HasDatabaseName("IX_Policies_RoleId_Name");
            
        builder.HasIndex(e => e.Name);
        builder.HasIndex(e => e.Resource);
        builder.HasIndex(e => e.Action);

        // Navigation Properties
        builder.HasOne(e => e.Role)
            .WithMany(r => r.Policies)
            .HasForeignKey(e => e.RoleId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.ToTable("Policies");
    }
}
