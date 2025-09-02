using Catalog.Application.Interfaces;
using Serilog;
using Serilog.Configuration;

namespace Catalog.Infrastructure.Logging;

public static class SerilogExtensions {
    public static LoggerConfiguration RabbitMq(this LoggerSinkConfiguration loggerConfiguration,
                                               ILogEventPublisher           logEventPublisher
    ) {
        return loggerConfiguration.Sink(new RabbitMqSink(logEventPublisher));
    }
}