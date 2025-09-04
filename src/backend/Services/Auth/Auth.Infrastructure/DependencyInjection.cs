using System.Text;
using Auth.Application.Repositories;
using Auth.Domain.Database;
using Auth.Domain.Entities;
using Auth.Infrastructure.Contexts;
using Auth.Infrastructure.Options;
using Auth.Infrastructure.Repositories;
using Auth.Infrastructure.Services;
using Auth.Infrastructure.Extensions;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Scrutor;

namespace Auth.Infrastructure;

/// <summary>
/// Infrastructure katmanının bağımlılıklarını yapılandırmak için kullanılır.
/// </summary>
public static class DependencyInjection {
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration) {
        #region Database

        services.Configure<DatabaseOptions>(configuration.GetSection("DatabaseOptions"));

        var databaseOptions = configuration.GetSection("DatabaseOptions").Get<DatabaseOptions>();
        services.AddDbContext<AuthDbContext>(options => {
                                                 options.UseNpgsql(databaseOptions?.ConnectionString ??
                                                                   configuration
                                                                       .GetConnectionString("SqlServer"));
                                             });


        services.AddScoped<IUnitOfWork>(srv => srv.GetRequiredService<AuthDbContext>());

        #endregion


        #region Idendity

        services
            .AddIdentity<User, Role>(opt => {
                                         opt.Password.RequiredLength         = 1;
                                         opt.Password.RequireNonAlphanumeric = false;
                                         opt.Password.RequireDigit           = false;
                                         opt.Password.RequireLowercase       = false;
                                         opt.Password.RequireUppercase       = false;
                                         opt.Lockout.MaxFailedAccessAttempts = 5;
                                         opt.Lockout.DefaultLockoutTimeSpan  = TimeSpan.FromMinutes(5);
                                         opt.SignIn.RequireConfirmedEmail    = true;
                                     })
            .AddEntityFrameworkStores<AuthDbContext>()
            .AddDefaultTokenProviders();

        services.Configure<JwtOptions>(configuration.GetSection("Jwt"));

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

        #endregion

        #region MassTransit

        services.AddMassTransitConfiguration(configuration);

        #endregion

        return services;
    }
}