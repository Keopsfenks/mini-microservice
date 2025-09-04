using Auth.Application.Dtos;
using Auth.Application.Features.Authentication.Commands;
using MediatR;
using TS.Result;

namespace Auth.Api.Modules;

public static class AuthModule {
    public static void RegisterAuthRoutes(this IEndpointRouteBuilder app) {
        RouteGroupBuilder group = app.MapGroup("/api/auth").WithTags("Auth");

        group.MapPost("login",
                      async (ISender sender, LoginRequest request, CancellationToken cancellationToken) => {
                          var response = await sender.Send(request, cancellationToken);
                          return response.IsSuccessful ? Results.Ok(response) : Results.InternalServerError(response);
                      })
            .Produces<Result<LoginResponseDto>>();

        group.MapPost("logout",
                      async (ISender sender, LogoutRequest request, CancellationToken cancellationToken) => {
                          var response = await sender.Send(request, cancellationToken);
                          return response.IsSuccessful ? Results.Ok(response) : Results.InternalServerError(response);
                      })
            .Produces<Result<bool>>();

        group.MapPost("logout-all",
                      async (ISender           sender,
                             LogoutAllRequest  request,
                             CancellationToken cancellationToken
                      ) => {
                          var response = await sender.Send(request, cancellationToken);
                          return response.IsSuccessful ? Results.Ok(response) : Results.InternalServerError(response);
                      })
            .Produces<Result<bool>>();

        group.MapPost("refresh-token",
                      async (ISender             sender,
                             RefreshTokenRequest request,
                             CancellationToken   cancellationToken
                      ) => {
                          var response = await sender.Send(request, cancellationToken);
                          return response.IsSuccessful ? Results.Ok(response) : Results.InternalServerError(response);
                      })
            .Produces<Result<bool>>();

        group.MapPost("register",
                      async (ISender sender, RegisterRequest request, CancellationToken cancellationToken) => {
                          var response = await sender.Send(request, cancellationToken);
                          return response.IsSuccessful ? Results.Ok(response) : Results.InternalServerError(response);
                      })
            .Produces<Result<UserDto>>();
    }
}