using Microsoft.OpenApi.Models;

namespace Logger.Api.Installers;

public static class ExternalServiceInstaller {
    public static IServiceCollection AddExternalServices(this IServiceCollection services) {
        services.AddControllers();
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(c => {
                                   c.SwaggerDoc("v1", new OpenApiInfo {
                                                                          Title   = "Logger API",
                                                                          Version = "v1",
                                                                          Description
                                                                              = "Centralized logging service for microservices architecture"
                                                                      });
                               });

        // Add HttpClient for external services
        services.AddHttpClient();

        // Add CORS
        services.AddCors(options => {
                             options.AddPolicy("AllowAll", policy => {
                                                               policy.AllowAnyOrigin()
                                                                   .AllowAnyMethod()
                                                                   .AllowAnyHeader();
                                                           });
                         });

        return services;
    }
}