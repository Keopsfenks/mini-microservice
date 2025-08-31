using Catalog.Api.Middlewares;
using Catalog.Application;
using Catalog.Infrastructure;

namespace Catalog.Api.Installers;

public static class InternalServiceInstaller {
    public static IServiceCollection
        AddInternalServices(this IServiceCollection services, IConfiguration configuration) {
        services.AddApplication();
        services.AddInfrastructure(configuration);
        services.AddCors();
        services.AddExceptionHandler<ExceptionHandler>().AddProblemDetails();
        return services;
    }
}