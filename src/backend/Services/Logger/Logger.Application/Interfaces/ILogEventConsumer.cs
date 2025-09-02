using Logger.Domain.Events;

namespace Logger.Application.Interfaces;

public interface ILogEventConsumer
{
    Task ProcessLogEventAsync(LogEvent logEvent, CancellationToken cancellationToken = default);
}
