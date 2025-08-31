using Catalog.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Catalog.Infrastructure.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product> {
    public void Configure(EntityTypeBuilder<Product> builder) {
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(100);
        
        builder.Property(x => x.Description)
            .HasMaxLength(500);
        
        builder.Property(x => x.BasePrice)
            .HasPrecision(18, 2);
        
        builder.Property(x => x.Barcode)
            .HasMaxLength(50);
        
        builder.Property(x => x.Brand)
            .HasMaxLength(100);

        builder.OwnsOne(x => x.Type, typeBuilder => {
                                         typeBuilder.Property(t => t.VariantType)
                                             .HasConversion<string>()
                                             .IsRequired();
                                         typeBuilder.Property(t => t.Value)
                                             .IsRequired()
                                             .HasMaxLength(50);
                                     });
        
        // Category relationship
        builder.HasOne(x => x.Category)
            .WithMany(x => x.Products)
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.SetNull);
        
        // Variants relationship
        builder.HasMany(x => x.Variants)
            .WithOne(x => x.Product)
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}