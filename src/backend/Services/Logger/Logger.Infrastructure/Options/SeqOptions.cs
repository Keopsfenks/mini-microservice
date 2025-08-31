namespace Logger.Infrastructure.Options;

/// <summary>
/// Seq configuration options
/// </summary>
public sealed class SeqOptions {
    public string Url                      { get; set; } = default!;
    public string ApiKey                   { get; set; } = string.Empty;
    public string BufferBaseFilename       { get; set; } = "logs/seq-buffer";
    public long   BufferFileSizeLimitBytes { get; set; } = 5242880; // 5MB
    public long   EventBodyLimitBytes      { get; set; } = 262144;  // 256KB
}