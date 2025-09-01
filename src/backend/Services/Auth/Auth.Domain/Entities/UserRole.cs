using Auth.Domain.Abstractions;

namespace Auth.Domain.Entities;

public sealed class UserRole : Entity
{
    public Guid           UserId     { get; set; }
    public Guid           RoleId     { get; set; }
    public DateTimeOffset AssignedAt { get; set; } = DateTimeOffset.UtcNow;
    
    // Navigation Properties
    public User User { get; set; } = default!;
    public Role Role { get; set; } = default!;
}