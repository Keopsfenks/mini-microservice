using Logger.Infrastructure.Options;
using Serilog;
using Serilog.Sinks.Elasticsearch;

namespace Logger.Api.Installers;

public static class SerilogInstaller {
    public static IServiceCollection AddSerilogConfiguration(this IServiceCollection services,
                                                             IConfiguration          configuration
    ) {
        var elasticsearchOptions = configuration.GetSection("ElasticsearchOptions").Get<ElasticsearchOptions>();
        var seqOptions           = configuration.GetSection("SeqOptions").Get<SeqOptions>();
        var loggingOptions       = configuration.GetSection("LoggingOptions").Get<LoggingOptions>();

        var loggerConfiguration = new LoggerConfiguration()
            .ReadFrom.Configuration(configuration)
            .Enrich.FromLogContext()
            .WriteTo.Console();

        if (elasticsearchOptions != null && !string.IsNullOrEmpty(elasticsearchOptions.Url)) {
            loggerConfiguration.WriteTo.Elasticsearch(new ElasticsearchSinkOptions(new Uri(elasticsearchOptions.Url)) {
                                                          AutoRegisterTemplate
                                                              = elasticsearchOptions.AutoRegisterTemplate,
                                                          AutoRegisterTemplateVersion
                                                              = AutoRegisterTemplateVersion.ESv7,
                                                          IndexFormat      = elasticsearchOptions.IndexFormat,
                                                          NumberOfShards   = elasticsearchOptions.NumberOfShards,
                                                          NumberOfReplicas = elasticsearchOptions.NumberOfReplicas
                                                      });
        }

        if (seqOptions != null && !string.IsNullOrEmpty(seqOptions.Url)) {
            loggerConfiguration.WriteTo.Seq(seqOptions.Url);
        }

        if (loggingOptions?.FileOptions != null) {
            loggerConfiguration.WriteTo.File(
                                             loggingOptions.FileOptions.Path,
                                             rollingInterval: Enum.Parse<RollingInterval>(loggingOptions.FileOptions
                                                 .RollingInterval),
                                             retainedFileCountLimit: loggingOptions.FileOptions.RetainedFileCountLimit,
                                             fileSizeLimitBytes: loggingOptions.FileOptions.FileSizeLimitBytes
                                            );
        }

        Log.Logger = loggerConfiguration.CreateLogger();

        return services;
    }
}