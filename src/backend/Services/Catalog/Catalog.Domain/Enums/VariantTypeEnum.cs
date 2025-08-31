using System.ComponentModel.DataAnnotations;

namespace Catalog.Domain.Enums;

public enum VariantTypeEnum {
    [Display(Name = "Renk")]
    Color,

    [Display(Name = "Beden")]
    Size,

    [Display(Name = "Malzeme")]
    Material,

    [Display(Name = "Stil")]
    Style,

    [Display(Name = "Uzunluk")]
    Length,

    [Display(Name = "Ağırlık")]
    Weight,

    [Display(Name = "Hacim")]
    Volume,

    [Display(Name = "Kapasite")]
    Capacity
}