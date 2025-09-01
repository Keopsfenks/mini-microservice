using Catalog.Application.Dtos;
using Catalog.Application.Features.Commands.Variants;
using Catalog.Application.Features.Queries.Products;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TS.Result;

namespace Catalog.Api.Modules;

public static class VariantModule {
    public static void RegisterVariantRoutes(this IEndpointRouteBuilder app) {
        RouteGroupBuilder group = app.MapGroup("/api/variants").WithTags("Variants").RequireAuthorization();

        #region CRUD Operations

        group.MapPost(string.Empty,
                      async ([FromServices] ISender    sender,
                             CreateVariantRequest request,
                             CancellationToken         cancellationToken
                      ) => {
                          var response = await sender.Send(request, cancellationToken);
                          return response.IsSuccessful ? Results.Ok(response) : Results.InternalServerError(response);
                      })
            .RequireAuthorization("CreatePolicy")
            .Produces<Result<VariantDto>>();

        group.MapGet(string.Empty,
                     async ([FromServices] ISender sender, CancellationToken cancellationToken) => {
                         ResultVariantsRequest request = new();

                         var response = await sender.Send(request, cancellationToken);
                         return Results.Ok(response);
                     })
            .RequireAuthorization("GetPolicy")
            .Produces<IQueryable<VariantDto>>();

        #endregion

        #region Stock Management

        group.MapPut("{id:guid}/stock",
                     async ([FromServices] ISender    sender,
                            Guid                      id,
                            UpdateStockRequest request,
                            CancellationToken         cancellationToken
                     ) => {
                         request = request with { VariantId = id };
                         var response = await sender.Send(request, cancellationToken);
                         return response.IsSuccessful ? Results.Ok(response) : Results.InternalServerError(response);
                     })
            .RequireAuthorization("UpdatePolicy")
            .Produces<Result<VariantDto>>();

        #endregion
    }
}