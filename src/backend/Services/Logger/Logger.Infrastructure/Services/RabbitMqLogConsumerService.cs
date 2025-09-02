using Logger.Application.Interfaces;
using Logger.Domain.Events;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using Logger.Infrastructure.Options;
using MediatR;
using Microsoft.Extensions.Options;

namespace Logger.Infrastructure.Services;

public class RabbitMqLogConsumerService : BackgroundService {
    private readonly IConnection                         _connection;
    private readonly IModel                              _channel;
    private readonly ILogEventConsumer                   _logEventConsumer;
    private readonly ILogger<RabbitMqLogConsumerService> _logger;
    private readonly IMediator                           _mediator;
    private readonly RabbitMqOptions                     _options;

    public RabbitMqLogConsumerService(IOptions<RabbitMqOptions>           options,
                                      ILogger<RabbitMqLogConsumerService> logger,
                                      IMediator                           mediator,
                                      ILogEventConsumer                   logEventConsumer
    ) {
        _options          = options.Value;
        _logger           = logger;
        _mediator         = mediator;
        _logEventConsumer = logEventConsumer;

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

    protected override async Task ExecuteAsync(CancellationToken stoppingToken) {
        var consumer = new EventingBasicConsumer(_channel);

        consumer.Received += async (model, ea) => {
                                 try {
                                     var body    = ea.Body.ToArray();
                                     var message = Encoding.UTF8.GetString(body);

                                     var logEvent = JsonConvert.DeserializeObject<LogEvent>(message);
                                     if (logEvent != null) {
                                         await _logEventConsumer.ProcessLogEventAsync(logEvent, stoppingToken);
                                         _channel.BasicAck(deliveryTag: ea.DeliveryTag, multiple: false);
                                     }
                                     else {
                                         _logger.LogWarning("Failed to deserialize log event: {Message}", message);
                                         _channel.BasicNack(deliveryTag: ea.DeliveryTag, multiple: false,
                                                            requeue: false);
                                     }
                                 }
                                 catch (Exception ex) {
                                     _logger.LogError(ex, "Error processing log event");
                                     _channel.BasicNack(deliveryTag: ea.DeliveryTag, multiple: false, requeue: true);
                                 }
                             };

        _channel.BasicConsume(queue: _options.QueueName, autoAck: false, consumer: consumer);

        _logger.LogInformation("RabbitMQ Log Consumer started. Waiting for messages...");

        // Service çalışmaya devam etsin
        await Task.Delay(Timeout.Infinite, stoppingToken);
    }

    public override void Dispose() {
        _channel?.Close();
        _channel?.Dispose();
        _connection?.Close();
        _connection?.Dispose();
        base.Dispose();
    }
}