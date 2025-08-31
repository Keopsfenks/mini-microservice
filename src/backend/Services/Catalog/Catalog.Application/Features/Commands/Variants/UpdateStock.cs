using System.Net;
using Catalog.Application.Dtos;
using Catalog.Application.Repositories;
using Catalog.Domain.Database;
using Catalog.Domain.Entities;
using FluentValidation;
using Mapster;
using MediatR;
using TS.Result;

namespace Catalog.Application.Features.Commands.Variants;

public sealed record UpdateStockRequest(
    Guid    VariantId,
    decimal NewQuantity
) : IRequest<Result<VariantDto>>;

file sealed class Validator : AbstractValidator<UpdateStockRequest> {
    public Validator() {
        RuleFor(x => x.VariantId)
            .NotEmpty().WithMessage("Varyant ID boş olamaz.");

        RuleFor(x => x.NewQuantity)
            .GreaterThanOrEqualTo(0).WithMessage("Stok miktarı 0'dan küçük olamaz.");
    }
}

internal sealed record UpdateStockHandler(
    ICatalogRepository<Variant> Repository,
    IUnitOfWork                Database
) : IRequestHandler<UpdateStockRequest, Result<VariantDto>> {
    public async Task<Result<VariantDto>> Handle(UpdateStockRequest request, CancellationToken cancellationToken) {
        var variant = await Repository.FirstOrDefaultAsync(x => x.Id == request.VariantId, cancellationToken);

        if (variant is null)
            return ((int)HttpStatusCode.NotFound, "Varyant bulunamadı.");

        variant.UpdateStock(request.NewQuantity);

        var result = Repository.Update(variant);

        if (!result.IsKeySet)
            return ((int)HttpStatusCode.InternalServerError, "Stok güncellenemedi.");

        await Database.SaveChangesAsync(cancellationToken);

        VariantDto dto = result.Entity.Adapt<VariantDto>();
        return dto;
    }
}