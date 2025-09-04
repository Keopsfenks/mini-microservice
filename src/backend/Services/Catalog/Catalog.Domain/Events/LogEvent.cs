namespace Catalog.Domain.Events;

public sealed class LogEvent {
    public string                     Level       { get; set; } = string.Empty;
    public string                     Message     { get; set; } = string.Empty;
    public string?                    Exception   { get; set; }
    public DateTime                   Timestamp   { get; set; }
    public string                     ServiceName { get; set; } = "Catalog";
    public string?                    TraceId     { get; set; }
    public string?                    UserId      { get; set; }
    public Dictionary<string, object> Properties  { get; set; } = new();
}