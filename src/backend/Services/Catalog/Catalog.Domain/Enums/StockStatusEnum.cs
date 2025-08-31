using System.ComponentModel.DataAnnotations;

namespace Catalog.Domain.Enums;

public enum StockStatusEnum {
    [Display(Name = "Stok Var")]
    InStock = 1,

    [Display(Name = "Stok Bitti")]
    OutOfStock = 2,

    [Display(Name = "Stok Az")]
    LowStock = 3,
}