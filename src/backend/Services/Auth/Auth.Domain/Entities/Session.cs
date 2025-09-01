using Auth.Domain.Abstractions;

namespace Auth.Domain.Entities;

public sealed class Session : Entity {
    public string   AccessToken        { get; set; } = default!;
    public DateTimeOffset AccessTokenExpiry  { get; set; }
    public string   RefreshToken       { get; set; } = default!;
    public DateTimeOffset RefreshTokenExpiry { get; set; }
    public bool     IsActive           { get; set; } = true;
    
    public DateTimeOffset? RevokedAt    { get; set; }

    // Foreign Key - One User has Many Sessions
    public Guid UserId { get; set; }
    public User User   { get; set; } = default!;
}