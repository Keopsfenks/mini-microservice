using Catalog.Domain.Events;

namespace Catalog.Application.Interfaces;

public interface ILogEventPublisher
{
    Task PublishLogEventAsync(LogEvent logEvent, CancellationToken cancellationToken = default);
}
