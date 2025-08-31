namespace Logger.Infrastructure.Options;

/// <summary>
/// Logging configuration options
/// </summary>
public sealed class LoggingOptions {
    public MinimumLevelOptions MinimumLevel { get; set; } = new();
    public FileOptions         FileOptions  { get; set; } = new();
}

/// <summary>
/// Minimum level configuration
/// </summary>
public sealed class MinimumLevelOptions {
    public string Default { get; set; } = "Information";

    public Dictionary<string, string> Override { get; set; } = new() {
                                                                         ["Microsoft"] = "Warning",
                                                                         ["System"]    = "Warning"
                                                                     };
}

/// <summary>
/// File logging options
/// </summary>
public sealed class FileOptions {
    public string Path                   { get; set; } = "logs/logger-api-.txt";
    public string RollingInterval        { get; set; } = "Day";
    public int    RetainedFileCountLimit { get; set; } = 7;
    public long   FileSizeLimitBytes     { get; set; } = 10485760; // 10MB
}