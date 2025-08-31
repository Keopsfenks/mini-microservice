using Catalog.Domain.Abstractions;
using Catalog.Domain.Enums;

namespace Catalog.Domain.Entities;

public sealed record ProductStatus {
    public VariantTypeEnum VariantType { get; set; }
    public string          Value       { get; set; } = string.Empty;
}

public class Product : Entity {
    public         Guid?    CategoryId { get; set; }
    public virtual Category Category   { get; set; }

    public string        Name        { get; set; } = string.Empty;
    public string?       Description { get; set; }
    public ProductStatus Type        { get; set; } = new ProductStatus();

    public decimal BasePrice { get; set; }
    public string? Barcode   { get; set; }
    public string? Brand     { get; set; }

    public virtual ICollection<Variant> Variants    { get; set; } = new List<Variant>();

    public Product() { }

    public Product(string name, Guid? categoryId = null) {
        Name       = name;
        CategoryId = categoryId;
    }
}