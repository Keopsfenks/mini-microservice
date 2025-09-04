namespace Shared.Infrastructure.Outbox;

/// <summary>
/// Outbox message for reliable event publishing
/// </summary>
public sealed class OutboxMessage {
    public Guid      Id          { get; set; } = Guid.NewGuid();
    public string    Type        { get; set; } = string.Empty;
    public string    Content     { get; set; } = string.Empty;
    public DateTime  CreatedAt   { get; set; } = DateTime.UtcNow;
    public DateTime? ProcessedAt { get; set; }
    public bool      IsProcessed { get; set; }
    public string?   Error       { get; set; }
    public int       RetryCount  { get; set; }
}