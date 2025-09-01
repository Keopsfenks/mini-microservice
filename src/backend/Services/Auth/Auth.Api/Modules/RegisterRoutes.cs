namespace Auth.Api.Modules;

public static class RouteRegistrar {
    public static void RegisterRoutes(this IEndpointRouteBuilder app) {
        app.RegisterAuthenticationRoutes();
    }
}