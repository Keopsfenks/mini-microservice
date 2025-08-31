using Logger.Domain.Abstractions;
using Logger.Domain.Enums;

namespace Logger.Domain.Entities;

/// <summary>
/// Represents a log entry in the system
/// </summary>
public class LogEntry : Entity {
    public LogLevel                    Level         { get; set; }
    public LogSource                   Source        { get; set; }
    public string                      Message       { get; set; } = string.Empty;
    public string?                     Exception     { get; set; }
    public string?                     StackTrace    { get; set; }
    public string?                     RequestPath   { get; set; }
    public string?                     RequestMethod { get; set; }
    public string?                     UserAgent     { get; set; }
    public string?                     IpAddress     { get; set; }
    public string?                     UserId        { get; set; }
    public string?                     CorrelationId { get; set; }
    public Dictionary<string, object>? Properties    { get; set; }
    public DateTimeOffset              Timestamp     { get; set; }

    public LogEntry() {
        Timestamp = DateTimeOffset.UtcNow;
        CreateAt  = Timestamp;
    }

    public LogEntry(LogLevel level, LogSource source, string message)
        : this() {
        Level   = level;
        Source  = source;
        Message = message;
    }
}