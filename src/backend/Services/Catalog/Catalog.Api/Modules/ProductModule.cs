using Catalog.Application.Dtos;
using Catalog.Application.Features.Commands.Products;
using Catalog.Application.Features.Queries.Variants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TS.Result;

namespace Catalog.Api.Modules;

public static class ProductModule {
    public static void RegisterProductRoutes(this IEndpointRouteBuilder app) {
        RouteGroupBuilder group = app.MapGroup("/api/products").WithTags("Products").RequireAuthorization();

        #region CRUD Operations

        group.MapPost(string.Empty,
                      async ([FromServices] ISender    sender,
                             CreateProductRequest request,
                             CancellationToken         cancellationToken
                      ) => {
                          var response = await sender.Send(request, cancellationToken);
                          return response.IsSuccessful ? Results.Ok(response) : Results.InternalServerError(response);
                      })
            .RequireAuthorization("CreatePolicy")
            .Produces<Result<ProductDto>>();

        group.MapPut("{id:guid}",
                     async ([FromServices] ISender    sender,
                            Guid                      id,
                            UpdateProductRequest request,
                            CancellationToken         cancellationToken
                     ) => {
                         request = request with { Id = id };
                         var response = await sender.Send(request, cancellationToken);
                         return response.IsSuccessful ? Results.Ok(response) : Results.InternalServerError(response);
                     })
            .RequireAuthorization("UpdatePolicy")
            .Produces<Result<ProductDto>>();

        group.MapDelete("{id:guid}",
                        async ([FromServices] ISender sender, Guid id, CancellationToken cancellationToken) => {
                            DeleteProductRequest request = new(id);

                            var response = await sender.Send(request, cancellationToken);
                            return response.IsSuccessful ? Results.Ok(response) : Results.InternalServerError(response);
                        })
            .RequireAuthorization("DeletePolicy")
            .Produces<Result<ProductDto>>();

        group.MapGet("{id:guid}",
                     async ([FromServices] ISender sender, Guid id, CancellationToken cancellationToken) => {
                         ResultByIdProduct request = new(id);

                         var response = await sender.Send(request, cancellationToken);
                         return response.IsSuccessful ? Results.Ok(response) : Results.InternalServerError(response);
                     })
            .RequireAuthorization("GetPolicy")
            .Produces<Result<ProductDto>>();

        group.MapGet(string.Empty,
                     async ([FromServices] ISender sender, CancellationToken cancellationToken) => {
                         ResultProductsRequest request = new();

                         var response = await sender.Send(request, cancellationToken);
                         return Results.Ok(response);
                     })
            .RequireAuthorization("GetPolicy")
            .Produces<IQueryable<ProductDto>>();

        #endregion
    }
}