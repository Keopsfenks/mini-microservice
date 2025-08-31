using Logger.Application.Repositories;
using Logger.Domain.Database;
using Logger.Domain.Entities;
using Logger.Infrastructure.Contexts;
using Logger.Infrastructure.Options;
using Logger.Infrastructure.Repositories;
using Logger.Infrastructure.Services;
using Logger.Infrastructure.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using Serilog.Events;
using Serilog.Sinks.Elasticsearch;

namespace Logger.Infrastructure;

public static class DependencyInjection {
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration) {
        services.Configure<DatabaseOptions>(configuration.GetSection("DatabaseOptions"));
        services.Configure<ElasticsearchOptions>(configuration.GetSection("ElasticsearchOptions"));
        services.Configure<SeqOptions>(configuration.GetSection("SeqOptions"));
        services.Configure<LoggingOptions>(configuration.GetSection("LoggingOptions"));
        services.Configure<RabbitMqConsumerOptions>(configuration.GetSection("RabbitMQ"));

        var databaseOptions      = configuration.GetSection("DatabaseOptions").Get<DatabaseOptions>();
        var elasticsearchOptions = configuration.GetSection("ElasticsearchOptions").Get<ElasticsearchOptions>();
        var seqOptions           = configuration.GetSection("SeqOptions").Get<SeqOptions>();
        var loggingOptions       = configuration.GetSection("LoggingOptions").Get<LoggingOptions>();

        services.AddDbContext<LoggerDbContext>(options => {
                                                   options.UseNpgsql(databaseOptions?.ConnectionString ??
                                                                     configuration
                                                                         .GetConnectionString("SqlServer"));

                                                   if (databaseOptions?.EnableSensitiveDataLogging == true) {
                                                       options.EnableSensitiveDataLogging();
                                                   }

                                                   if (databaseOptions?.EnableDetailedErrors == true) {
                                                       options.EnableDetailedErrors();
                                                   }
                                               });

        services.AddScoped<IUnitOfWork, LoggerDbContext>();

        services.Scan(scan => scan
                          .FromAssemblyOf<LoggerRepository<LogEntry>>()
                          .AddClasses(classes => classes.AssignableTo(typeof(ILoggerRepository<>)))
                          .AsImplementedInterfaces()
                          .WithScopedLifetime());

        services.AddSingleton<ILoggerService, LoggerService>();
        services.AddSingleton<IElasticsearchService, ElasticsearchService>();
        services.AddSingleton<ISeqService, SeqService>();
        services.AddHostedService<RabbitMqEventConsumer>();

        var loggerConfiguration = new LoggerConfiguration()
            .MinimumLevel.Information()
            .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
            .MinimumLevel.Override("System", LogEventLevel.Warning)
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

        var logger = loggerConfiguration.CreateLogger();
        services.AddLogging(loggingBuilder => loggingBuilder.AddSerilog(logger, dispose: true));

        return services;
    }
}