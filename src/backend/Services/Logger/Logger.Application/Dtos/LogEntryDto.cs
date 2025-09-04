using Logger.Domain.Enums;

namespace Logger.Application.Dtos;

/// <summary>
/// Data transfer object for log entries
/// </summary>
public sealed record LogEntryDto {
    public Guid                        Id            { get; init; }
    public LogLevel                    Level         { get; init; }
    public LogSource                   Source        { get; init; }
    public string                      Message       { get; init; } = string.Empty;
    public string?                     Exception     { get; init; }
    public string?                     StackTrace    { get; init; }
    public string?                     RequestPath   { get; init; }
    public string?                     RequestMethod { get; init; }
    public string?                     UserAgent     { get; init; }
    public string?                     IpAddress     { get; init; }
    public string?                     UserId        { get; init; }
    public string?                     CorrelationId { get; init; }
    public Dictionary<string, object>? Properties    { get; init; }
    public DateTimeOffset              Timestamp     { get; init; }
    public DateTimeOffset              CreateAt      { get; init; }
}