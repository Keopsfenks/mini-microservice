using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Catalog.Infrastructure.Consumers;
using Shared.Infrastructure.Saga;

namespace Catalog.Infrastructure.Extensions;

public static class MassTransitExtensions {
    public static IServiceCollection AddMassTransitConfiguration(this IServiceCollection services,
                                                                 IConfiguration          configuration
    ) {
        services.AddMassTransit(x => {
                                    // Add consumers
                                    x.AddConsumer<UserRegisteredEventConsumer>();
                                    x.AddConsumer<DeleteUserCommandConsumer>();

                                    // Add saga state machine
                                    x.AddSagaStateMachine<UserDatabaseCreationSaga, UserDatabaseCreationSagaState>()
                                        .InMemoryRepository(); // For production, use persistent storage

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