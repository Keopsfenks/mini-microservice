using System.Net;
using Catalog.Application.Dtos;
using Catalog.Application.Repositories;
using Catalog.Domain.Database;
using Catalog.Domain.Entities;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TS.Result;

namespace Catalog.Application.Features.Commands.Variants;

public sealed record DeleteVariantRequest(
    Guid Id
) : IRequest<Result<VariantDto>>;

internal sealed record DeleteVariantHandler(
    ICatalogRepository<Variant> Repository,
    IUnitOfWork                Database
) : IRequestHandler<DeleteVariantRequest, Result<VariantDto>> {
    public async Task<Result<VariantDto>> Handle(DeleteVariantRequest request, CancellationToken cancellationToken) {
        Variant? variant = await Repository.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

        if (variant is null)
            return ((int)HttpStatusCode.NotFound, "Varyant bulunamadı.");

        var result = Repository.SoftDelete(variant);

        if (result.State != EntityState.Modified)
            return ((int)HttpStatusCode.InternalServerError, "Varyant silinirken bir hata oluştu.");

        await Database.SaveChangesAsync(cancellationToken);

        var dto = result.Entity.Adapt<VariantDto>();
        return dto;
    }
}