using System.Text;
using System.Text.Json;
using Catalog.Application.Interfaces;
using Catalog.Domain.Events;
using Catalog.Infrastructure.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace Catalog.Infrastructure.Services;

public class LogEventPublisher : ILogEventPublisher, IDisposable {
    private readonly IConnection                _connection;
    private readonly IModel                     _channel;
    private readonly ILogger<LogEventPublisher> _logger;
    private readonly RabbitMqOptions            _options;

    public LogEventPublisher(IOptions<RabbitMqOptions> options, ILogger<LogEventPublisher> logger) {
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

        _channel.ExchangeDeclare(
                                 exchange: _options.ExchangeName,
                                 type: ExchangeType.Topic,
                                 durable: true,
                                 autoDelete: false);

        _channel.QueueDeclare(
                              queue: _options.QueueName,
                              durable: true,
                              exclusive: false,
                              autoDelete: false);

        _channel.QueueBind(
                           queue: _options.QueueName,
                           exchange: _options.ExchangeName,
                           routingKey: _options.RoutingKey);

        _logger.LogInformation("RabbitMQ connection established successfully");
    }

    public Task PublishLogEventAsync(LogEvent logEvent, CancellationToken cancellationToken = default) {
        try {
            var message = JsonSerializer.Serialize(logEvent, new JsonSerializerOptions {
                                                                     PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                                                                     WriteIndented        = true
                                                                 });

            var body = Encoding.UTF8.GetBytes(message);

            var properties = _channel.CreateBasicProperties();
            properties.Persistent  = true;
            properties.ContentType = "application/json";
            properties.MessageId   = Guid.NewGuid().ToString();
            properties.Timestamp   = new AmqpTimestamp(DateTimeOffset.UtcNow.ToUnixTimeSeconds());
            properties.Headers = new Dictionary<string, object> {
                                                                    ["service_name"] = logEvent.ServiceName,
                                                                    ["log_level"]    = logEvent.Level,
                                                                    ["trace_id"]     = logEvent.TraceId ?? string.Empty
                                                                };

            _channel.BasicPublish(
                                  exchange: _options.ExchangeName,
                                  routingKey: _options.RoutingKey,
                                  basicProperties: properties,
                                  body: body);

            _logger.LogInformation("Log event published successfully from {ServiceName}", logEvent.ServiceName);
        }
        catch (Exception ex) {
            _logger.LogError(ex, "Failed to publish log event from {ServiceName}", logEvent.ServiceName);
            throw;
        }

        return Task.CompletedTask;
    }

    public void Dispose() {
        _channel?.Dispose();
        _connection?.Dispose();
    }
}