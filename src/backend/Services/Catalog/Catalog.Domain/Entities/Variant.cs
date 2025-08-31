using Catalog.Domain.Abstractions;
using Catalog.Domain.Enums;

namespace Catalog.Domain.Entities;

public sealed record Stock {
    public decimal         Quantity { get; set; }
    public StockStatusEnum Status   { get; set; }
}

public class Variant : Entity {
    public         Guid    ProductId { get; set; }
    public virtual Product Product   { get; set; } = new Product();

    public string Sku     { get; set; } = string.Empty;
    public string Barcode { get; set; } = string.Empty;

    public Stock   Stock         { get; set; } = new Stock();
    public string  Brand         { get; set; } = string.Empty;
    public int     Guarantee     { get; set; }
    public decimal PurchasePrice { get; set; }
    public decimal SalePrice     { get; set; }

    public decimal MinimumStock { get; set; } = 0;
    public string  Unit         { get; set; } = string.Empty;


    public void UpdateStock(decimal quantity) {
        Stock.Quantity = quantity;

        if (Stock.Quantity <= 0)
            Stock.Status = StockStatusEnum.OutOfStock;
        else if (Stock.Quantity < MinimumStock)
            Stock.Status = StockStatusEnum.LowStock;
        else
            Stock.Status = StockStatusEnum.InStock;
    }

    public bool EntryStock(decimal quantity) {
        Stock.Quantity += quantity;

        if (Stock.Quantity <= 0)
            Stock.Status = StockStatusEnum.OutOfStock;
        else if (Stock.Quantity < MinimumStock)
            Stock.Status = StockStatusEnum.LowStock;
        else
            Stock.Status = StockStatusEnum.InStock;

        return true;
    }

    public bool ExitStock(decimal quantity, bool respectStock = true) {
        if (respectStock && Stock.Quantity < quantity)
            return false;

        Stock.Quantity -= quantity;

        if (Stock.Quantity <= 0)
            Stock.Status = StockStatusEnum.OutOfStock;
        else if (Stock.Quantity < MinimumStock)
            Stock.Status = StockStatusEnum.LowStock;
        else
            Stock.Status = StockStatusEnum.InStock;

        return true;
    }
}