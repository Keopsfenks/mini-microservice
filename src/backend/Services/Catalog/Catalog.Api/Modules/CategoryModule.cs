using Catalog.Application.Dtos;
using Catalog.Application.Features.Commands.Categories;
using Catalog.Application.Features.Queries.Categories;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TS.Result;

namespace Catalog.Api.Modules;

public static class CategoryModule {
    public static void RegisterCategoryRoutes(this IEndpointRouteBuilder app) {
        RouteGroupBuilder group = app.MapGroup("/api/categories").WithTags("Categories").RequireAuthorization();

        #region CRUD Operations

        group.MapPost(string.Empty,
                      async ([FromServices] ISender    sender,
                             CreateCategoryRequest request,
                             CancellationToken         cancellationToken
                      ) => {
                          var response = await sender.Send(request, cancellationToken);
                          return response.IsSuccessful ? Results.Ok(response) : Results.InternalServerError(response);
                      })
            .RequireAuthorization("CreatePolicy")
            .Produces<Result<CategoryDto>>();

        group.MapPut("{id:guid}",
                     async ([FromServices] ISender    sender,
                            Guid                      id,
                            UpdateCategoryRequest request,
                            CancellationToken         cancellationToken
                     ) => {
                         request = request with { Id = id };
                         var response = await sender.Send(request, cancellationToken);
                         return response.IsSuccessful ? Results.Ok(response) : Results.InternalServerError(response);
                     })
            .RequireAuthorization("UpdatePolicy")
            .Produces<Result<CategoryDto>>();

        group.MapDelete("{id:guid}",
                        async ([FromServices] ISender sender, Guid id, CancellationToken cancellationToken) => {
                            DeleteCategoryRequest request = new(id);

                            var response = await sender.Send(request, cancellationToken);
                            return response.IsSuccessful ? Results.Ok(response) : Results.InternalServerError(response);
                        })
            .RequireAuthorization("DeletePolicy")
            .Produces<Result<CategoryDto>>();

        group.MapGet("{id:guid}",
                     async ([FromServices] ISender sender, Guid id, CancellationToken cancellationToken) => {
                         ResultByIdCategory request = new(id);

                         var response = await sender.Send(request, cancellationToken);
                         return response.IsSuccessful ? Results.Ok(response) : Results.InternalServerError(response);
                     })
            .RequireAuthorization("GetPolicy")
            .Produces<Result<CategoryDto>>();

        group.MapGet(string.Empty,
                     async ([FromServices] ISender sender, CancellationToken cancellationToken) => {
                         ResultCategoriesRequest request = new();

                         var response = await sender.Send(request, cancellationToken);
                         return Results.Ok(response);
                     })
            .RequireAuthorization("GetPolicy")
            .Produces<IQueryable<CategoryDto>>();

        #endregion
    }
}