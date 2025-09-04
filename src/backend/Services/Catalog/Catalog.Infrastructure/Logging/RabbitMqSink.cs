using Catalog.Application.Interfaces;
using Catalog.Domain.Events;
using Serilog.Core;
using Serilog.Events;
using LogEvent = Serilog.Events.LogEvent;

namespace Catalog.Infrastructure.Logging;

public class RabbitMqSink : ILogEventSink {
    private readonly ILogEventPublisher _logEventPublisher;

    public RabbitMqSink(ILogEventPublisher logEventPublisher) {
        _logEventPublisher = logEventPublisher;
    }

    public void Emit(LogEvent logEvent) {
        try {
            var customLogEvent = new Domain.Events.LogEvent {
                                                                Level       = logEvent.Level.ToString(),
                                                                Message     = logEvent.RenderMessage(),
                                                                Exception   = logEvent.Exception?.ToString(),
                                                                Timestamp   = logEvent.Timestamp.DateTime,
                                                                ServiceName = "Catalog",
                                                                TraceId     = GetPropertyValue(logEvent, "TraceId"),
                                                                UserId      = GetPropertyValue(logEvent, "UserId"),
                                                                Properties  = ExtractProperties(logEvent)
                                                            };

            Task.Run(async () => await _logEventPublisher.PublishLogEventAsync(customLogEvent));
        }
        catch {
            // Logging hatalarını görmezden gel
        }
    }

    private string? GetPropertyValue(LogEvent logEvent, string propertyName) {
        return logEvent.Properties.TryGetValue(propertyName, out var value)
                   ? value?.ToString()?.Trim('"')
                   : null;
    }

    private Dictionary<string, object> ExtractProperties(LogEvent logEvent) {
        var properties = new Dictionary<string, object>();

        foreach (var property in logEvent.Properties) {
            if (property.Key != "TraceId" && property.Key != "UserId") {
                properties[property.Key] = property.Value.ToString() ?? string.Empty;
            }
        }

        return properties;
    }
}