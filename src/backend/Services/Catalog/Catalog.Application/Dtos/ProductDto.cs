using Catalog.Domain.Enums;

namespace Catalog.Application.Dtos;

public sealed record ProductStatusDto {
    public VariantTypeEnum VariantType { get; set; }
    public string          Value       { get; set; } = string.Empty;
}

public sealed class ProductDto {
    public Guid?            CategoryId   { get; set; }
    public CategoryDto?     Category     { get; set; }
    public string           Name         { get; set; } = string.Empty;
    public string?          Description  { get; set; }
    public ProductStatusDto Type         { get; set; } = new();
    public decimal          BasePrice    { get; set; }
    public string?          Barcode      { get; set; }
    public string?          Brand        { get; set; }
    public List<VariantDto> Variants     { get; set; } = new();
    public int              VariantCount { get; set; }
}