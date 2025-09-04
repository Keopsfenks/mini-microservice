using Catalog.Domain.Events;

namespace Catalog.Application.Interfaces;

public interface IEventPublisher {
    Task PublishAsync<TEvent>(TEvent @event, CancellationToken cancellationToken = default) where TEvent : CatalogEvent;

    Task PublishAsync<TEvent>(TEvent @event, string routingKey, CancellationToken cancellationToken = default)
        where TEvent : CatalogEvent;
}