using Catalog.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Catalog.Infrastructure.Configurations;

public class VariantConfiguration : IEntityTypeConfiguration<Variant> {
    public void Configure(EntityTypeBuilder<Variant> builder) {
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Sku)
            .IsRequired()
            .HasMaxLength(50);
        
        builder.Property(x => x.Barcode)
            .HasMaxLength(50);
        
        builder.Property(x => x.Brand)
            .HasMaxLength(100);
        
        builder.Property(x => x.PurchasePrice)
            .HasPrecision(18, 2);
        
        builder.Property(x => x.SalePrice)
            .HasPrecision(18, 2);
        
        builder.Property(x => x.MinimumStock)
            .HasPrecision(18, 2);
        
        builder.Property(x => x.Unit)
            .HasMaxLength(20);
        
        // Product relationship
        builder.HasOne(x => x.Product)
            .WithMany(x => x.Variants)
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.OwnsOne(x => x.Stock, stockBuilder => {
                                          stockBuilder.Property(s => s.Quantity)
                                              .HasPrecision(18, 2);
                                          stockBuilder.Property(s => s.Status)
                                              .HasConversion<string>()
                                              .IsRequired();
                                      });
        
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}