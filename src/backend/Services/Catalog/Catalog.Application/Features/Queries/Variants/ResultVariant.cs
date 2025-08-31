using Catalog.Application.Dtos;
using Catalog.Application.Repositories;
using Catalog.Domain.Entities;
using Mapster;
using MediatR;

namespace Catalog.Application.Features.Queries.Variants;

public sealed record ResultProductsRequest : IRequest<IQueryable<ProductDto>>;

internal sealed record ResultProductsHandler(
    ICatalogRepository<Product> Repository
) : IRequestHandler<ResultProductsRequest, IQueryable<ProductDto>> {
    public Task<IQueryable<ProductDto>> Handle(ResultProductsRequest request, CancellationToken cancellationToken) {
        var response = Repository.GetAll();

        var entities = response.Select(x => x.Adapt<ProductDto>());

        return Task.FromResult(entities);
    }
}