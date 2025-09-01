using Auth.Domain.Abstractions;

namespace Auth.Domain.Entities;

public sealed class Policy : Entity
{
    public string Name     { get; set; } = default!;
    public string Resource { get; set; } = default!; // "User", "Product" etc.
    public string Action   { get; set; } = default!; // "Create", "Read", "Update", "Delete"
    
    // Foreign Key - One Role has Many Policies
    public Guid RoleId { get; set; }
    public Role Role   { get; set; } = default!;
}