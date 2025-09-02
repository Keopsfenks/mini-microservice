using Logger.Application.Interfaces;
using Logger.Domain.Events;
using Microsoft.Extensions.Logging;
using Serilog;

namespace Logger.Infrastructure.Services;

public class LogEventConsumer : ILogEventConsumer {
    private readonly Microsoft.Extensions.Logging.ILogger<LogEventConsumer> _logger;

    public LogEventConsumer(Microsoft.Extensions.Logging.ILogger<LogEventConsumer> logger) {
        _logger = logger;
    }

    public async Task ProcessLogEventAsync(LogEvent logEvent, CancellationToken cancellationToken = default) {
        try {
            // Log event'i Serilog ile işle
            var logLevel = ParseLogLevel(logEvent.Level);

            using (Serilog.Context.LogContext.PushProperty("ServiceName", logEvent.ServiceName))
                using (Serilog.Context.LogContext.PushProperty("TraceId", logEvent.TraceId))
                    using (Serilog.Context.LogContext.PushProperty("UserId", logEvent.UserId)) {
                        // Properties'leri context'e ekle
                        foreach (var property in logEvent.Properties) {
                            Serilog.Context.LogContext.PushProperty(property.Key, property.Value);
                        }

                        if (!string.IsNullOrEmpty(logEvent.Exception)) {
                            Log.Write(logLevel, logEvent.Exception, "{Message} from {ServiceName}",
                                      logEvent.Message, logEvent.ServiceName);
                        }
                        else {
                            Log.Write(logLevel, "{Message} from {ServiceName}",
                                      logEvent.Message, logEvent.ServiceName);
                        }
                    }

            await Task.CompletedTask;
        }
        catch (Exception ex) {
            _logger.LogError(ex, "Failed to process log event from {ServiceName}", logEvent.ServiceName);
        }
    }

    private static Serilog.Events.LogEventLevel ParseLogLevel(string level) {
        return level.ToLowerInvariant() switch {
                   "verbose"     => Serilog.Events.LogEventLevel.Verbose,
                   "debug"       => Serilog.Events.LogEventLevel.Debug,
                   "information" => Serilog.Events.LogEventLevel.Information,
                   "warning"     => Serilog.Events.LogEventLevel.Warning,
                   "error"       => Serilog.Events.LogEventLevel.Error,
                   "fatal"       => Serilog.Events.LogEventLevel.Fatal,
                   _             => Serilog.Events.LogEventLevel.Information
               };
    }
}