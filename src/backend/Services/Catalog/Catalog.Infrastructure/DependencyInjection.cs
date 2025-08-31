using Catalog.Application.Interfaces;
using Catalog.Domain.Database;
using Catalog.Infrastructure.Context;
using Catalog.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Scrutor;

namespace Catalog.Infrastructure;

/// <summary>
/// Infrastructure katmanının bağımlılıklarını yapılandırmak için kullanılır.
/// </summary>
public static class DependencyInjection {
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration) {
        #region Database

        services.AddDbContext<CatalogDbContext>(options =>
                                                    options.UseNpgsql(configuration
                                                                          .GetConnectionString("SqlServer")));


        services.AddScoped<IUnitOfWork>(srv => srv.GetRequiredService<CatalogDbContext>());

        #endregion

        #region Services

        services.Scan(opt => opt
                          .FromAssemblies(typeof(DependencyInjection).Assembly)
                          .AddClasses(publicOnly: false)
                          .UsingRegistrationStrategy(RegistrationStrategy.Skip)
                          .AsImplementedInterfaces()
                          .WithScopedLifetime()
                     );

        #endregion

        #region RabbitMQ

        services.Configure<RabbitMqOptions>(configuration.GetSection("RabbitMQ"));
        services.AddSingleton<IEventPublisher, RabbitMqEventPublisher>();

        #endregion

        return services;
    }
}