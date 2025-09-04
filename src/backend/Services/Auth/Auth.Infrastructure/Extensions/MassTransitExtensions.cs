using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Auth.Infrastructure.Consumers;

namespace Auth.Infrastructure.Extensions;

public static class MassTransitExtensions {
    public static IServiceCollection AddMassTransitConfiguration(this IServiceCollection services,
                                                                 IConfiguration          configuration
    ) {
        services.AddMassTransit(x => {
                                    // Add consumers
                                    x.AddConsumer<DeleteUserCommandConsumer>();
                                    x.AddConsumer<UserDatabaseCreationFailedEventConsumer>();

                                    x.UsingRabbitMq((context, cfg) => {
                                                        var rabbitMqSettings = configuration.GetSection("RabbitMQ");
                                                        cfg.Host(rabbitMqSettings["HostName"] ?? "localhost", h => {
                                                                     h.Username(rabbitMqSettings["UserName"] ??
                                                                                    "guest");
                                                                     h.Password(rabbitMqSettings["Password"] ??
                                                                                    "guest");
                                                                 });

                                                        cfg.ConfigureEndpoints(context);
                                                    });
                                });

        return services;
    }
}