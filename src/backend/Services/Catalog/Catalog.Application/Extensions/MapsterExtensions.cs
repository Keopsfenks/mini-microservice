using Mapster;
using Microsoft.Extensions.DependencyInjection;

namespace Catalog.Application.Extensions;

public static class MapsterExtensions
{
    public static IServiceCollection AddMapster(this IServiceCollection services)
    {
        var config = TypeAdapterConfig.GlobalSettings;
        
        // Scan for mappings in the current assembly
        config.Scan(typeof(MapsterExtensions).Assembly);
        
        services.AddSingleton(config);
        
        return services;
    }
}
