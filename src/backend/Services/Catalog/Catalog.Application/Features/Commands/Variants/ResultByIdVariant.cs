using System.Net;
using Catalog.Application.Dtos;
using Catalog.Application.Repositories;
using Catalog.Domain.Entities;
using Mapster;
using MediatR;
using TS.Result;

namespace Catalog.Application.Features.Commands.Variants;

public sealed record ResultByIdVariant(Guid Id)
    : IRequest<Result<VariantDto>>;
    
internal sealed record ResultByIdVariantHandler
    (ICatalogRepository<Variant> VariantRepository)
    : IRequestHandler<ResultByIdVariant, Result<VariantDto>>
{
    public async Task<Result<VariantDto>> Handle(ResultByIdVariant request, CancellationToken cancellationToken) {
        Variant? variant
            = await VariantRepository
                  .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

        if (variant is null)
            return ((int)HttpStatusCode.NotFound, "Ürün bulunamadı.");

        VariantDto dto = variant.Adapt<VariantDto>();
        return dto;
    }
}