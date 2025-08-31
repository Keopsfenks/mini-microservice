using System.Text;
using System.Text.Json;
using Logger.Application.Features.Commands.CreateLogEntry;
using Logger.Domain.Events;
using Logger.Domain.Enums;
using MediatR;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using LogLevel = Logger.Domain.Enums.LogLevel;

namespace Logger.Infrastructure.Services;

public class RabbitMqConsumerOptions {
    public string HostName     { get; set; } = "rabbitmq";
    public int    Port         { get; set; } = 5672;
    public string UserName     { get; set; } = "admin";
    public string Password     { get; set; } = "admin123";
    public string VirtualHost  { get; set; } = "/";
    public string ExchangeName { get; set; } = "catalog.events";
    public string QueueName    { get; set; } = "logger.events";
    public string RoutingKey   { get; set; } = "catalog.event";
}

public class RabbitMqEventConsumer : BackgroundService {
    private readonly IConnection                    _connection;
    private readonly IModel                         _channel;
    private readonly ILogger<RabbitMqEventConsumer> _logger;
    private readonly IMediator                      _mediator;
    private readonly RabbitMqConsumerOptions        _options;

    public RabbitMqEventConsumer(IOptions<RabbitMqConsumerOptions> options,
                                 ILogger<RabbitMqEventConsumer>    logger,
                                 IMediator                         mediator
    ) {
        _options  = options.Value;
        _logger   = logger;
        _mediator = mediator;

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

        _logger.LogInformation("RabbitMQ consumer connection established successfully");
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken) {
        var consumer = new EventingBasicConsumer(_channel);
        consumer.Received += async (model, ea) => await ProcessMessage(ea);

        _channel.BasicConsume(
                              queue: _options.QueueName,
                              autoAck: false,
                              consumer: consumer);

        _logger.LogInformation("RabbitMQ consumer started successfully");

        return Task.CompletedTask;
    }

    private async Task ProcessMessage(BasicDeliverEventArgs ea) {
        try {
            var body    = ea.Body.ToArray();
            var message = Encoding.UTF8.GetString(body);

            _logger.LogInformation("Received message: {Message}", message);

            // Deserialize the event
            var eventType = ea.BasicProperties.Headers?["event_type"]?.ToString();
            if (string.IsNullOrEmpty(eventType)) {
                _logger.LogWarning("Event type not found in message headers");
                _channel.BasicAck(ea.DeliveryTag, false);
                return;
            }

            // Create log entry based on event type
            var logEntry = await CreateLogEntryFromEvent(eventType, message, ea.BasicProperties);
            if (logEntry != null) {
                await _mediator.Send(logEntry);
                _logger.LogInformation("Log entry created successfully for event: {EventType}", eventType);
            }

            _channel.BasicAck(ea.DeliveryTag, false);
        }
        catch (Exception ex) {
            _logger.LogError(ex, "Error processing message");
            _channel.BasicNack(ea.DeliveryTag, false, true);
        }
    }

    private async Task<CreateLogEntryRequest?> CreateLogEntryFromEvent(string           eventType,
                                                                       string           message,
                                                                       IBasicProperties properties
    ) {
        try {
            var correlationId = properties.Headers?["correlation_id"]?.ToString();

            switch (eventType) {
                case "ProductCreated":
                    var productCreatedEvent
                        = JsonSerializer.Deserialize<ProductCreatedEvent>(message, new JsonSerializerOptions {
                                                                              PropertyNameCaseInsensitive = true
                                                                          });

                    if (productCreatedEvent != null) {
                        return new CreateLogEntryRequest(
                                                         Level: LogLevel.Information,
                                                         Source: LogSource.CatalogApi,
                                                         Message:
                                                         $"Product created: {productCreatedEvent.ProductName} (ID: {productCreatedEvent.ProductId})",
                                                         UserId: productCreatedEvent.UserId,
                                                         CorrelationId: correlationId,
                                                         Properties: new Dictionary<string, object> {
                                                                         ["ProductId"]
                                                                             = productCreatedEvent.ProductId,
                                                                         ["ProductName"] = productCreatedEvent
                                                                             .ProductName,
                                                                         ["CategoryId"]
                                                                             = productCreatedEvent.CategoryId,
                                                                         ["BasePrice"]
                                                                             = productCreatedEvent.BasePrice,
                                                                         ["Brand"]     = productCreatedEvent.Brand,
                                                                         ["Barcode"]   = productCreatedEvent.Barcode,
                                                                         ["EventType"] = eventType
                                                                     }
                                                        );
                    }

                break;

                case "ProductUpdated":
                    var productUpdatedEvent
                        = JsonSerializer.Deserialize<ProductUpdatedEvent>(message, new JsonSerializerOptions {
                                                                              PropertyNameCaseInsensitive = true
                                                                          });

                    if (productUpdatedEvent != null) {
                        return new CreateLogEntryRequest(
                                                         Level: LogLevel.Information,
                                                         Source: LogSource.CatalogApi,
                                                         Message:
                                                         $"Product updated: {productUpdatedEvent.ProductName} (ID: {productUpdatedEvent.ProductId})",
                                                         UserId: productUpdatedEvent.UserId,
                                                         CorrelationId: correlationId,
                                                         Properties: new Dictionary<string, object> {
                                                                         ["ProductId"]
                                                                             = productUpdatedEvent.ProductId,
                                                                         ["ProductName"] = productUpdatedEvent
                                                                             .ProductName,
                                                                         ["CategoryId"]
                                                                             = productUpdatedEvent.CategoryId,
                                                                         ["BasePrice"]
                                                                             = productUpdatedEvent.BasePrice,
                                                                         ["Brand"]     = productUpdatedEvent.Brand,
                                                                         ["Barcode"]   = productUpdatedEvent.Barcode,
                                                                         ["Changes"]   = productUpdatedEvent.Changes,
                                                                         ["EventType"] = eventType
                                                                     }
                                                        );
                    }

                break;

                case "ProductDeleted":
                    var productDeletedEvent
                        = JsonSerializer.Deserialize<ProductDeletedEvent>(message, new JsonSerializerOptions {
                                                                              PropertyNameCaseInsensitive = true
                                                                          });

                    if (productDeletedEvent != null) {
                        return new CreateLogEntryRequest(
                                                         Level: LogLevel.Warning,
                                                         Source: LogSource.CatalogApi,
                                                         Message:
                                                         $"Product deleted: {productDeletedEvent.ProductName} (ID: {productDeletedEvent.ProductId})",
                                                         UserId: productDeletedEvent.UserId,
                                                         CorrelationId: correlationId,
                                                         Properties: new Dictionary<string, object> {
                                                                         ["ProductId"]
                                                                             = productDeletedEvent.ProductId,
                                                                         ["ProductName"] = productDeletedEvent
                                                                             .ProductName,
                                                                         ["CategoryId"]
                                                                             = productDeletedEvent.CategoryId,
                                                                         ["EventType"] = eventType
                                                                     }
                                                        );
                    }

                break;

                case "CategoryCreated":
                    var categoryCreatedEvent
                        = JsonSerializer.Deserialize<CategoryCreatedEvent>(message, new JsonSerializerOptions {
                                                                               PropertyNameCaseInsensitive
                                                                                   = true
                                                                           });

                    if (categoryCreatedEvent != null) {
                        return new CreateLogEntryRequest(
                                                         Level: LogLevel.Information,
                                                         Source: LogSource.CatalogApi,
                                                         Message:
                                                         $"Category created: {categoryCreatedEvent.CategoryName} (ID: {categoryCreatedEvent.CategoryId})",
                                                         UserId: categoryCreatedEvent.UserId,
                                                         CorrelationId: correlationId,
                                                         Properties: new Dictionary<string, object> {
                                                                         ["CategoryId"] = categoryCreatedEvent
                                                                             .CategoryId,
                                                                         ["CategoryName"]
                                                                             = categoryCreatedEvent.CategoryName,
                                                                         ["Description"] = categoryCreatedEvent
                                                                             .Description,
                                                                         ["EventType"] = eventType
                                                                     }
                                                        );
                    }

                break;

                case "CategoryUpdated":
                    var categoryUpdatedEvent
                        = JsonSerializer.Deserialize<CategoryUpdatedEvent>(message, new JsonSerializerOptions {
                                                                               PropertyNameCaseInsensitive
                                                                                   = true
                                                                           });

                    if (categoryUpdatedEvent != null) {
                        return new CreateLogEntryRequest(
                                                         Level: LogLevel.Information,
                                                         Source: LogSource.CatalogApi,
                                                         Message:
                                                         $"Category updated: {categoryUpdatedEvent.CategoryName} (ID: {categoryUpdatedEvent.CategoryId})",
                                                         UserId: categoryUpdatedEvent.UserId,
                                                         CorrelationId: correlationId,
                                                         Properties: new Dictionary<string, object> {
                                                                         ["CategoryId"] = categoryUpdatedEvent
                                                                             .CategoryId,
                                                                         ["CategoryName"]
                                                                             = categoryUpdatedEvent.CategoryName,
                                                                         ["Description"] = categoryUpdatedEvent
                                                                             .Description,
                                                                         ["Changes"]   = categoryUpdatedEvent.Changes,
                                                                         ["EventType"] = eventType
                                                                     }
                                                        );
                    }

                break;

                case "CategoryDeleted":
                    var categoryDeletedEvent
                        = JsonSerializer.Deserialize<CategoryDeletedEvent>(message, new JsonSerializerOptions {
                                                                               PropertyNameCaseInsensitive
                                                                                   = true
                                                                           });

                    if (categoryDeletedEvent != null) {
                        return new CreateLogEntryRequest(
                                                         Level: LogLevel.Warning,
                                                         Source: LogSource.CatalogApi,
                                                         Message:
                                                         $"Category deleted: {categoryDeletedEvent.CategoryName} (ID: {categoryDeletedEvent.CategoryId})",
                                                         UserId: categoryDeletedEvent.UserId,
                                                         CorrelationId: correlationId,
                                                         Properties: new Dictionary<string, object> {
                                                                         ["CategoryId"] = categoryDeletedEvent
                                                                             .CategoryId,
                                                                         ["CategoryName"]
                                                                             = categoryDeletedEvent.CategoryName,
                                                                         ["EventType"] = eventType
                                                                     }
                                                        );
                    }

                break;

                default:
                    _logger.LogWarning("Unknown event type: {EventType}", eventType);
                break;
            }
        }
        catch (Exception ex) {
            _logger.LogError(ex, "Error creating log entry from event: {EventType}", eventType);
        }

        return null;
    }

    public override void Dispose() {
        _channel?.Dispose();
        _connection?.Dispose();
        base.Dispose();
    }
}