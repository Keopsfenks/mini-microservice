using System.Text;
using System.Text.Json;
using Catalog.Application.Interfaces;
using Catalog.Domain.Events;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace Catalog.Infrastructure.Services;

public class RabbitMqOptions {
    public string HostName     { get; set; } = "rabbitmq";
    public int    Port         { get; set; } = 5672;
    public string UserName     { get; set; } = "admin";
    public string Password     { get; set; } = "admin123";
    public string VirtualHost  { get; set; } = "/";
    public string ExchangeName { get; set; } = "catalog.events";
    public string QueueName    { get; set; } = "logger.events";
    public string RoutingKey   { get; set; } = "catalog.event";
}

public class RabbitMqEventPublisher : IEventPublisher, IDisposable {
    private readonly IConnection                     _connection;
    private readonly IModel                          _channel;
    private readonly ILogger<RabbitMqEventPublisher> _logger;
    private readonly RabbitMqOptions                 _options;

    public RabbitMqEventPublisher(IOptions<RabbitMqOptions> options, ILogger<RabbitMqEventPublisher> logger) {
        _options = options.Value;
        _logger  = logger;

        var factory = new ConnectionFactory {
                                                HostName    = _options.HostName,
                                                Port        = _options.Port,
                                                UserName    = _options.UserName,
                                                Password    = _options.Password,
                                                VirtualHost = _options.VirtualHost
                                            };

        _connection = factory.CreateConnection();
        _channel    = _connection.CreateModel();

        // Declare exchange
        _channel.ExchangeDeclare(
                                 exchange: _options.ExchangeName,
                                 type: ExchangeType.Topic,
                                 durable: true,
                                 autoDelete: false);

        // Declare queue
        _channel.QueueDeclare(
                              queue: _options.QueueName,
                              durable: true,
                              exclusive: false,
                              autoDelete: false);

        // Bind queue to exchange
        _channel.QueueBind(
                           queue: _options.QueueName,
                           exchange: _options.ExchangeName,
                           routingKey: _options.RoutingKey);

        _logger.LogInformation("RabbitMQ connection established successfully");
    }

    public Task PublishAsync<TEvent>(TEvent @event, CancellationToken cancellationToken = default)
        where TEvent : CatalogEvent {
        return PublishAsync(@event, _options.RoutingKey, cancellationToken);
    }

    public Task PublishAsync<TEvent>(TEvent @event, string routingKey, CancellationToken cancellationToken = default)
        where TEvent : CatalogEvent {
        try {
            var message = JsonSerializer.Serialize(@event, new JsonSerializerOptions {
                                                               PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                                                               WriteIndented        = true
                                                           });

            var body = Encoding.UTF8.GetBytes(message);

            var properties = _channel.CreateBasicProperties();
            properties.Persistent  = true;
            properties.ContentType = "application/json";
            properties.MessageId   = @event.Id.ToString();
            properties.Timestamp   = new AmqpTimestamp(DateTimeOffset.UtcNow.ToUnixTimeSeconds());
            properties.Headers = new Dictionary<string, object> {
                                                                    ["event_type"] = @event.EventType,
                                                                    ["source"]     = @event.Source,
                                                                    ["correlation_id"] = @event.CorrelationId ??
                                                                        string.Empty
                                                                };

            _channel.BasicPublish(
                                  exchange: _options.ExchangeName,
                                  routingKey: routingKey,
                                  basicProperties: properties,
                                  body: body);

            _logger.LogInformation("Event published successfully: {EventType} with ID {EventId}", @event.EventType,
                                   @event.Id);
        }
        catch (Exception ex) {
            _logger.LogError(ex, "Failed to publish event: {EventType} with ID {EventId}", @event.EventType, @event.Id);
            throw;
        }

        return Task.CompletedTask;
    }

    public void Dispose() {
        _channel.Dispose();
        _connection.Dispose();
    }
}