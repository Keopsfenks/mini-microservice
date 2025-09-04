using Catalog.Domain.Abstractions;

namespace Catalog.Application.Dtos;

public sealed class CategoryDto : EntityDto {
    public string            Name             { get; set; } = string.Empty;
    public string?           Description      { get; set; }
    public string?           Color            { get; set; }
    public string?           Icon             { get; set; }
    public Guid?             ParentCategoryId { get; set; }
    public CategoryDto?      ParentCategory   { get; set; }
    public List<CategoryDto> SubCategories    { get; set; } = new();
    public int               ProductCount     { get; set; }
}