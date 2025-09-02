using Shared.Contracts.Events;

namespace Shared.Infrastructure.Outbox;

public interface IOutboxService
{
    Task AddAsync(IntegrationEvent integrationEvent, CancellationToken cancellationToken = default);
    Task<List<OutboxMessage>> GetUnprocessedMessagesAsync(int batchSize = 50, CancellationToken cancellationToken = default);
    Task MarkAsProcessedAsync(Guid messageId, CancellationToken cancellationToken = default);
    Task MarkAsFailedAsync(Guid messageId, string error, CancellationToken cancellationToken = default);
}
