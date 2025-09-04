namespace Logger.Application.Dtos;

/// <summary>
/// Data transfer object for log filters
/// </summary>
public sealed record LogFilterDto {
    public Guid            Id            { get; init; }
    public string          Name          { get; init; } = string.Empty;
    public string          Description   { get; init; } = string.Empty;
    public string?         LevelFilter   { get; init; }
    public string?         SourceFilter  { get; init; }
    public string?         MessageFilter { get; init; }
    public DateTimeOffset? StartDate     { get; init; }
    public DateTimeOffset? EndDate       { get; init; }
    public string?         UserId        { get; init; }
    public bool            IsDefault     { get; init; }
}