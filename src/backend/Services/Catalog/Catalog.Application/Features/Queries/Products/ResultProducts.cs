using Catalog.Application.Dtos;
using Catalog.Application.Repositories;
using Catalog.Domain.Entities;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Application.Features.Queries.Products;

public sealed record ResultProductsRequest : IRequest<IQueryable<ProductDto>>;

internal sealed record ResultProductsHandler(
    ICatalogRepository<Product> Repository
) : IRequestHandler<ResultProductsRequest, IQueryable<ProductDto>> {
    public async Task<IQueryable<ProductDto>>
        Handle(ResultProductsRequest request, CancellationToken cancellationToken) {
        var response = await Repository.GetAll()
                           .ToListAsync(cancellationToken);

        var entities = response.Select(x => x.Adapt<ProductDto>()).AsQueryable();

        return entities;
    }
}