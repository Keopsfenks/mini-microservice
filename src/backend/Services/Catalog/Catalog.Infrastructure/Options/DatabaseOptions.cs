namespace Catalog.Infrastructure.Options;

/// <summary>
/// Database configuration options
/// </summary>
public sealed class DatabaseOptions {
    public string ConnectionString           { get; set; } = default!;
    public int    MaxRetryCount              { get; set; } = 3;
    public int    CommandTimeout             { get; set; } = 30;
    public bool   EnableSensitiveDataLogging { get; set; } = false;
    public bool   EnableDetailedErrors       { get; set; } = false;
}