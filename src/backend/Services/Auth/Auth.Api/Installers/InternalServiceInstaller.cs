using Auth.Api.Middlewares;
using Auth.Application;
using Auth.Infrastructure;

namespace Auth.Api.Installers;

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