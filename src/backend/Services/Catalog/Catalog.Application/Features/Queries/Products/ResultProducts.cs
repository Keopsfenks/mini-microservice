using Catalog.Application.Dtos;
using Catalog.Application.Repositories;
using Catalog.Domain.Entities;
using Mapster;
using MediatR;

namespace Catalog.Application.Features.Queries.Products;

public sealed record ResultVariantsRequest : IRequest<IQueryable<VariantDto>>;

internal sealed record ResultVariantsHandler(
    ICatalogRepository<Variant> Repository) : IRequestHandler<ResultVariantsRequest, IQueryable<VariantDto>> 
{
    public Task<IQueryable<VariantDto>> Handle(ResultVariantsRequest request, CancellationToken cancellationToken) 
    {
        var response = Repository.GetAll();
        
        var entities = response.Select(x => x.Adapt<VariantDto>());
        
        return Task.FromResult(entities);
    }
}