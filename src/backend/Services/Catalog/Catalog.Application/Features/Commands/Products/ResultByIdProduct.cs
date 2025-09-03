using System.Net;
using Catalog.Application.Dtos;
using Catalog.Application.Repositories;
using Catalog.Domain.Entities;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TS.Result;

namespace Catalog.Application.Features.Commands.Products;

public sealed record ResultByIdProduct(
    Guid Id
)
    : IRequest<Result<ProductDto>>;

internal sealed record ResultByIdProductHandler(
    ICatalogRepository<Product> ProductRepository
)
    : IRequestHandler<ResultByIdProduct, Result<ProductDto>> {
    public async Task<Result<ProductDto>> Handle(ResultByIdProduct request, CancellationToken cancellationToken) {
        Product? product
            = await ProductRepository.Where(x => x.Id == request.Id).Include(x => x.Category)
                  .FirstOrDefaultAsync(cancellationToken);

        if (product is null)
            return ((int)HttpStatusCode.NotFound, "Ürün bulunamadı.");

        ProductDto dto = product.Adapt<ProductDto>();
        return dto;
    }
}