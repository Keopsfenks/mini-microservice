using System.Reflection;
using FluentValidation;
using Logger.Application.Behaviors;
using Logger.Application.Repositories;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace Logger.Application;

public static class DependencyInjection {
    public static IServiceCollection AddApplication(this IServiceCollection services) {
        services.AddMediatR(cfg => { cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()); });

        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));

        services.Scan(scan => scan
                          .FromAssemblyOf<ILoggerRepository<Logger.Domain.Entities.LogEntry>>()
                          .AddClasses(classes => classes.AssignableTo(typeof(ILoggerRepository<>)))
                          .AsImplementedInterfaces()
                          .WithScopedLifetime());

        return services;
    }
}