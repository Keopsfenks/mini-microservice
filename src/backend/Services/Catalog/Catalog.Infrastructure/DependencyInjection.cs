using System.Text;
using Catalog.Application.Interfaces;
using Catalog.Domain.Database;
using Catalog.Infrastructure.Contexts;
using Catalog.Infrastructure.Options;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics.Internal;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Scrutor;

namespace Catalog.Infrastructure;

/// <summary>
/// Infrastructure katmanının bağımlılıklarını yapılandırmak için kullanılır.
/// </summary>
public static class DependencyInjection {
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration) {
        services.Configure<DatabaseOptions>(configuration.GetSection("DatabaseOptions"));
        services.Configure<RabbitMqOptions>(configuration.GetSection("RabbitMQ"));
        services.Configure<JwtOptions>(configuration.GetSection("Jwt"));

        var databaseOptions = configuration.GetSection("DatabaseOptions").Get<DatabaseOptions>();
        var rabbitmqoptions = configuration.GetSection("RabbitMQ").Get<DatabaseOptions>();

        #region Database

        services.AddDbContext<CatalogDbContext>(options => {
                                                    options.UseNpgsql(databaseOptions?.ConnectionString ??
                                                                      configuration
                                                                          .GetConnectionString("SqlServer"));
                                                });


        services.AddScoped<IUnitOfWork>(srv => srv.GetRequiredService<CatalogDbContext>());

        #endregion

        #region JWT Authentication

        var jwtOptions = configuration.GetSection("Jwt").Get<JwtOptions>();
        if (jwtOptions != null) {
            services.AddAuthentication(options => {
                                           options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                                           options.DefaultChallengeScheme    = JwtBearerDefaults.AuthenticationScheme;
                                       })
                .AddJwtBearer(options => {
                                  options.TokenValidationParameters = new TokenValidationParameters {
                                                                          ValidateIssuer = true,
                                                                          ValidateAudience = true,
                                                                          ValidateLifetime = true,
                                                                          ValidateIssuerSigningKey = true,
                                                                          ValidIssuer = jwtOptions.Issuer,
                                                                          ValidAudience = jwtOptions.Audience,
                                                                          IssuerSigningKey
                                                                              = new SymmetricSecurityKey(Encoding
                                                                                  .UTF8
                                                                                  .GetBytes(jwtOptions
                                                                                      .SecretKey)),
                                                                          ClockSkew = TimeSpan.Zero
                                                                      };
                              });
        }

        #endregion

        #region Authorization Policies

        services.AddAuthorization(options => {
                                      options.AddPolicy("GetPolicy", policy => policy.RequireClaim("Policy", "get"));
                                      options.AddPolicy("UpdatePolicy",
                                                        policy => policy.RequireClaim("Policy", "update"));
                                      options.AddPolicy("CreatePolicy",
                                                        policy => policy.RequireClaim("Policy", "create"));
                                      options.AddPolicy("DeletePolicy",
                                                        policy => policy.RequireClaim("Policy", "delete"));

                                      options.AddPolicy("AdminOnly", policy => policy.RequireRole("admin"));
                                      options.AddPolicy("ModeratorOrAdmin",
                                                        policy => policy.RequireRole("admin", "mod"));
                                      options.AddPolicy("AuthenticatedUser",
                                                        policy => policy.RequireAuthenticatedUser());
                                  });

        #endregion

        #region Services

        services.Scan(opt => opt
                          .FromAssemblies(typeof(DependencyInjection).Assembly)
                          .AddClasses(publicOnly: false)
                          .UsingRegistrationStrategy(RegistrationStrategy.Skip)
                          .AsImplementedInterfaces()
                          .WithScopedLifetime()
                     );

        // RabbitMQ Log Publisher'ı singleton olarak kaydet
        services.AddSingleton<ILogEventPublisher, Services.LogEventPublisher>();

        #endregion

        return services;
    }
}