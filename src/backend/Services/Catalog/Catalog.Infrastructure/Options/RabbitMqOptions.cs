namespace Catalog.Infrastructure.Options;

public sealed class RabbitMqOptions {
    public string HostName     { get; set; } = "rabbitmq";
    public int    Port         { get; set; } = 5672;
    public string UserName     { get; set; } = "admin";
    public string Password     { get; set; } = "admin123";
    public string VirtualHost  { get; set; } = "/";
    public string ExchangeName { get; set; } = "catalog.events";
    public string QueueName    { get; set; } = "logger.events";
    public string RoutingKey   { get; set; } = "catalog.event";
}