using Shared.Contracts.Events;
using Shared.Infrastructure.Messaging;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace Shared.Infrastructure.Consumers;

public class UserRegisteredEventConsumer : IConsumer<UserRegisteredEvent>
{
    private readonly IIdempotencyService _idempotencyService;
    private readonly ILogger<UserRegisteredEventConsumer> _logger;

    public UserRegisteredEventConsumer(
        IIdempotencyService idempotencyService,
        ILogger<UserRegisteredEventConsumer> logger)
    {
        _idempotencyService = idempotencyService;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<UserRegisteredEvent> context)
    {
        var messageId = context.MessageId?.ToString() ?? context.Message.Id.ToString();
        
        if (await _idempotencyService.IsProcessedAsync(messageId, context.CancellationToken))
        {
            _logger.LogInformation("Message {MessageId} already processed, skipping", messageId);
            return;
        }

        try
        {
            _logger.LogInformation("Processing UserRegisteredEvent for user {UserId} with correlation {CorrelationId}", 
                context.Message.UserId, context.Message.CorrelationId);

            // Here you would implement business logic
            // For example: send welcome email, create user profile, etc.
            
            await _idempotencyService.MarkAsProcessedAsync(messageId, cancellationToken: context.CancellationToken);
            
            _logger.LogInformation("Successfully processed UserRegisteredEvent for user {UserId}", context.Message.UserId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to process UserRegisteredEvent for user {UserId}", context.Message.UserId);
            throw;
        }
    }
}
