using Catalog.Application.Dtos;
using Catalog.Application.Repositories;
using Catalog.Domain.Entities;
using Mapster;
using MediatR;

namespace Catalog.Application.Features.Queries.Categories;

public sealed record ResultCategoriesRequest : IRequest<IQueryable<CategoryDto>>;

internal sealed record ResultCategoriesHandler(
    ICatalogRepository<Category> Repository
) : IRequestHandler<ResultCategoriesRequest, IQueryable<CategoryDto>> {
    public Task<IQueryable<CategoryDto>> Handle(ResultCategoriesRequest request, CancellationToken cancellationToken) {
        var response = Repository.GetAll();

        var entities = response.Select(x => x.Adapt<CategoryDto>());

        return Task.FromResult(entities);
    }
}