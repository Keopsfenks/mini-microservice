using Catalog.Domain.Enums;

namespace Catalog.Application.Dtos;

public sealed record StockDto {
    public decimal         Quantity { get; set; }
    public StockStatusEnum Status   { get; set; }
}

public sealed class VariantDto {
    public Guid            ProductId     { get; set; }
    public string          Sku           { get; set; } = string.Empty;
    public string          Barcode       { get; set; } = string.Empty;
    public StockDto        Stock         { get; set; } = new();
    public string          Brand         { get; set; } = string.Empty;
    public int             Guarantee     { get; set; }
    public decimal         PurchasePrice { get; set; }
    public decimal         SalePrice     { get; set; }
    public decimal         MinimumStock  { get; set; }
    public string          Unit          { get; set; } = string.Empty;
}