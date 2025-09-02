using Shared.Contracts.Events;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace Shared.Infrastructure.Outbox;

public class OutboxService<TDbContext> : IOutboxService where TDbContext : DbContext
{
    private readonly TDbContext _dbContext;

    public OutboxService(TDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(IntegrationEvent integrationEvent, CancellationToken cancellationToken = default)
    {
        var outboxMessage = new OutboxMessage
        {
            Type = integrationEvent.GetType().Name,
            Content = JsonConvert.SerializeObject(integrationEvent),
            OccurredOn = integrationEvent.OccurredOn,
            CorrelationId = integrationEvent.CorrelationId
        };

        _dbContext.Set<OutboxMessage>().Add(outboxMessage);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<List<OutboxMessage>> GetUnprocessedMessagesAsync(int batchSize = 50, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Set<OutboxMessage>()
            .Where(x => x.ProcessedOn == null && x.RetryCount < 5)
            .OrderBy(x => x.OccurredOn)
            .Take(batchSize)
            .ToListAsync(cancellationToken);
    }

    public async Task MarkAsProcessedAsync(Guid messageId, CancellationToken cancellationToken = default)
    {
        var message = await _dbContext.Set<OutboxMessage>()
            .FirstOrDefaultAsync(x => x.Id == messageId, cancellationToken);
        
        if (message != null)
        {
            message.ProcessedOn = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task MarkAsFailedAsync(Guid messageId, string error, CancellationToken cancellationToken = default)
    {
        var message = await _dbContext.Set<OutboxMessage>()
            .FirstOrDefaultAsync(x => x.Id == messageId, cancellationToken);
        
        if (message != null)
        {
            message.Error = error;
            message.RetryCount++;
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
