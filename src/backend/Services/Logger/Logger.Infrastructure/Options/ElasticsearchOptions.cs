namespace Logger.Infrastructure.Options;

/// <summary>
/// Elasticsearch configuration options
/// </summary>
public sealed class ElasticsearchOptions {
    public string Url                         { get; set; } = default!;
    public string IndexFormat                 { get; set; } = "logger-logs-{0:yyyy.MM}";
    public bool   AutoRegisterTemplate        { get; set; } = true;
    public string AutoRegisterTemplateVersion { get; set; } = "ESv7";
    public int    NumberOfShards              { get; set; } = 1;
    public int    NumberOfReplicas            { get; set; } = 0;
}