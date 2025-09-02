using Auth.Domain.Abstractions;

namespace Auth.Domain.Entities;

/// <summary>
/// Represents a user session with refresh token information
/// </summary>
public sealed class Session : Entity
{
    public Guid UserId { get; set; }
    public string RefreshToken { get; set; } = default!;
    public DateTime ExpiresAt { get; set; }
    public bool IsRevoked { get; set; }
    public string? RevokedReason { get; set; }
    public DateTime? RevokedAt { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    
    // Navigation property
    public User User { get; set; } = default!;
    
    public bool IsActive => !IsRevoked && ExpiresAt > DateTime.UtcNow;
}
