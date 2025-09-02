using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Shared.Contracts.Events;

namespace Shared.Infrastructure.Outbox;

public class OutboxProcessor : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<OutboxProcessor> _logger;

    public OutboxProcessor(IServiceProvider serviceProvider, ILogger<OutboxProcessor> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var outboxService = scope.ServiceProvider.GetRequiredService<IOutboxService>();
                var publishEndpoint = scope.ServiceProvider.GetRequiredService<IPublishEndpoint>();

                var messages = await outboxService.GetUnprocessedMessagesAsync(50, stoppingToken);

                foreach (var message in messages)
                {
                    try
                    {
                        var eventType = Type.GetType($"Kayra.Shared.Contracts.Events.{message.Type}, Kayra.Shared.Contracts");
                        if (eventType != null)
                        {
                            var integrationEvent = JsonConvert.DeserializeObject(message.Content, eventType) as IntegrationEvent;
                            if (integrationEvent != null)
                            {
                                await publishEndpoint.Publish(integrationEvent, stoppingToken);
                                await outboxService.MarkAsProcessedAsync(message.Id, stoppingToken);
                                
                                _logger.LogInformation("Published outbox message {MessageId} of type {MessageType}", 
                                    message.Id, message.Type);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Failed to process outbox message {MessageId}", message.Id);
                        await outboxService.MarkAsFailedAsync(message.Id, ex.Message, stoppingToken);
                    }
                }

                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in outbox processor");
                await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
            }
        }
    }
}
