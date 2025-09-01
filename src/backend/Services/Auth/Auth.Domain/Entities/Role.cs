using Microsoft.AspNetCore.Identity;

namespace Auth.Domain.Entities;

public sealed class Role : IdentityRole<Guid>
{
    public string? Description { get; set; }
    public bool    IsActive    { get; set; } = true;
    
    public DateTimeOffset CreatedAt { get; set; }
    public Guid           CreatedBy { get; set; }

    // Navigation Properties
    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>(); // Many-to-Many
    public ICollection<Policy>   Policies  { get; set; } = new List<Policy>();   // One-to-Many
}