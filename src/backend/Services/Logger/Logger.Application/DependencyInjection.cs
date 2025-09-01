using System.Reflection;
using FluentValidation;
using Logger.Application.Behaviors;
using Logger.Application.Extensions;
using Logger.Application.Repositories;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace Logger.Application;

public static class DependencyInjection {
    public static IServiceCollection AddApplication(this IServiceCollection services) {
        services.AddMediatR(cfg => {
                                cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
                                cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(UnhandledExceptionBehaviour<,>));
                                cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
                                cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(PerformanceBehaviour<,>));
                            });
        services.AddMapster();

        services.Scan(scan => scan
                          .FromAssemblyOf<ILoggerRepository<Logger.Domain.Entities.LogEntry>>()
                          .AddClasses(classes => classes.AssignableTo(typeof(ILoggerRepository<>)))
                          .AsImplementedInterfaces()
                          .WithScopedLifetime());

        return services;
    }
}