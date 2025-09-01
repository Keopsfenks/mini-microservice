using System.Threading.RateLimiting;
using APIWeaver;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.OData;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.OpenApi.Models;

namespace Auth.Api.Installers;

public static class ExternalServiceInstaller {
    public static IServiceCollection AddExternalServices(this IServiceCollection services) {
        services.AddOpenApi("v1", options => {
                                      options.
                                          AddSecurityScheme("Bearer", scheme => {
                                                                          scheme.In           = ParameterLocation.Header;
                                                                          scheme.Type         = SecuritySchemeType.Http;
                                                                          scheme.Scheme       = "Bearer";
                                                                          scheme.BearerFormat = "JWT";
                                                                          scheme.Description  = "JWT Authorization header using the Bearer scheme.";
                                                                      });
                                  });
        
        services
            .AddControllers()
            .AddOData(opt =>
                          opt.Select()
                              .Filter()
                              .Count()
                              .Expand()
                              .OrderBy()
                              .SetMaxTop(null)
                     );
        services.AddRateLimiter(x =>
                                    x.AddFixedWindowLimiter("fixed", cfg => {
                                                                         cfg.QueueLimit  = 100;
                                                                         cfg.Window      = TimeSpan.FromSeconds(1);
                                                                         cfg.PermitLimit = 100;
                                                                         cfg.QueueProcessingOrder
                                                                             = QueueProcessingOrder.OldestFirst;
                                                                     })
                               );
        
        services.AddResponseCompression(opt => { opt.EnableForHttps = true; });
        return services;
    }
}