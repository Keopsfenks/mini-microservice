using Logger.Domain.Abstractions;

namespace Logger.Domain.Entities;

/// <summary>
/// Represents a saved log filter for querying logs
/// </summary>
public class LogFilter : Entity {
    public string          Name          { get; set; } = string.Empty;
    public string          Description   { get; set; } = string.Empty;
    public string?         LevelFilter   { get; set; }
    public string?         SourceFilter  { get; set; }
    public string?         MessageFilter { get; set; }
    public DateTimeOffset? StartDate     { get; set; }
    public DateTimeOffset? EndDate       { get; set; }
    public string?         UserId        { get; set; }
    public bool            IsDefault     { get; set; }

    public LogFilter() { }

    public LogFilter(string name, string description) {
        Name        = name;
        Description = description;
    }
}