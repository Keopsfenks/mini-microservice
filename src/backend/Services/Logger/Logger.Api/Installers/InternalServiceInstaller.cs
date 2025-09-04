using Logger.Application;
using Logger.Infrastructure;

namespace Logger.Api.Installers;

public static class InternalServiceInstaller {
    public static IServiceCollection
        AddInternalServices(this IServiceCollection services, IConfiguration configuration) {
        services.AddApplication();
        services.AddInfrastructure(configuration);

        return services;
    }
}