using Auth.Application.Dtos;
using Auth.Application.Features.Authentication;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TS.Result;

namespace Auth.Api.Modules;

public static class AuthenticationModule {
    public static void RegisterAuthenticationRoutes(this IEndpointRouteBuilder app) {
        RouteGroupBuilder group = app.MapGroup("/api/auth").WithTags("Authentication");

        #region Authentication Operations

        group.MapPost("/login",
                      async ([FromServices] ISender sender,
                             LoginRequest request,
                             CancellationToken cancellationToken
                      ) => {
                          var response = await sender.Send(request, cancellationToken);
                          return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
                      })
            .AllowAnonymous()
            .Produces<Result<LoginResponse>>();

        group.MapPost("/register",
                      async ([FromServices] ISender sender,
                             RegisterRequest request,
                             CancellationToken cancellationToken
                      ) => {
                          var response = await sender.Send(request, cancellationToken);
                          return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
                      })
            .AllowAnonymous()
            .Produces<Result<RegisterResponse>>();

        group.MapPost("/refresh-token",
                      async ([FromServices] ISender sender,
                             RefreshTokenRequest request,
                             CancellationToken cancellationToken
                      ) => {
                          var response = await sender.Send(request, cancellationToken);
                          return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
                      })
            .AllowAnonymous()
            .Produces<Result<RefreshTokenResponse>>();

        group.MapPost("/logout",
                      async ([FromServices] ISender sender,
                             LogoutRequest request,
                             CancellationToken cancellationToken
                      ) => {
                          var response = await sender.Send(request, cancellationToken);
                          return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
                      })
            .RequireAuthorization()
            .Produces<Result<LogoutResponse>>();

        #endregion
    }
}
