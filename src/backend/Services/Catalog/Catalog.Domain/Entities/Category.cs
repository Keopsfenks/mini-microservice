using Catalog.Domain.Abstractions;

namespace Catalog.Domain.Entities;

public class Category : Entity {
    public string  Name        { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Color       { get; set; }
    public string? Icon        { get; set; }
    
    public         Guid?     ParentCategoryId { get; set; }
    public virtual Category? ParentCategory   { get; set; }
    
    public virtual ICollection<Product>  Products      { get; set; } = new List<Product>();
    public virtual ICollection<Category> SubCategories { get; set; } = new List<Category>();
    
    public Category() { }
    
    public Category(string name, string? description = null) {
        Name        = name;
        Description = description;
    }
}