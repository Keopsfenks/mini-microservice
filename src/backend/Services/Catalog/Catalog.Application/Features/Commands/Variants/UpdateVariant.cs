using System.Net;
using Catalog.Application.Dtos;
using Catalog.Application.Repositories;
using Catalog.Domain.Database;
using Catalog.Domain.Entities;
using FluentValidation;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TS.Result;

namespace Catalog.Application.Features.Commands.Variants;

public sealed record UpdateVariantRequest(
    Guid     Id,
    string?  Sku,
    string?  Barcode,
    decimal? PurchasePrice,
    decimal? SalePrice,
    decimal? MinimumStock,
    string?  Unit,
    string?  Brand,
    int?     Guarantee,
    bool     IsActive = true
) : IRequest<Result<VariantDto>>;

file sealed class Validator : AbstractValidator<UpdateVariantRequest> {
    public Validator() {
        RuleFor(x => x.Sku)
            .NotEmpty().WithMessage("SKU boş olamaz.")
            .MaximumLength(50).WithMessage("SKU 50 karakterden uzun olamaz.")
            .When(x => !string.IsNullOrEmpty(x.Sku));

        RuleFor(x => x.Barcode)
            .MaximumLength(50).WithMessage("Barkod 50 karakterden uzun olamaz.")
            .When(x => !string.IsNullOrEmpty(x.Barcode));

        RuleFor(x => x.PurchasePrice)
            .GreaterThanOrEqualTo(0).WithMessage("Alış fiyatı 0'dan küçük olamaz.")
            .When(x => x.PurchasePrice.HasValue);

        RuleFor(x => x.SalePrice)
            .GreaterThanOrEqualTo(0).WithMessage("Satış fiyatı 0'dan küçük olamaz.")
            .When(x => x.SalePrice.HasValue);

        RuleFor(x => x.MinimumStock)
            .GreaterThanOrEqualTo(0).WithMessage("Minimum stok 0'dan küçük olamaz.")
            .When(x => x.MinimumStock.HasValue);

        RuleFor(x => x.Unit)
            .NotEmpty().WithMessage("Birim boş olamaz.")
            .MaximumLength(20).WithMessage("Birim 20 karakterden uzun olamaz.")
            .When(x => !string.IsNullOrEmpty(x.Unit));

        RuleFor(x => x.Brand)
            .MaximumLength(100).WithMessage("Marka 100 karakterden uzun olamaz.")
            .When(x => !string.IsNullOrEmpty(x.Brand));

        RuleFor(x => x.Guarantee)
            .GreaterThanOrEqualTo(0).WithMessage("Garanti süresi 0'dan küçük olamaz.")
            .When(x => x.Guarantee.HasValue);
    }
}

internal sealed record UpdateVariantHandler(
    ICatalogRepository<Variant> Repository,
    IUnitOfWork                Database
) : IRequestHandler<UpdateVariantRequest, Result<VariantDto>> {
    public async Task<Result<VariantDto>> Handle(UpdateVariantRequest request, CancellationToken cancellationToken) {
        Variant? variant = await Repository.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

        if (variant is null)
            return ((int)HttpStatusCode.NotFound, "Varyant bulunamadı.");

        // SKU veya barkod değişikliği varsa benzersizlik kontrolü yap
        if ((!string.IsNullOrEmpty(request.Sku)     && request.Sku     != variant.Sku) ||
            (!string.IsNullOrEmpty(request.Barcode) && request.Barcode != variant.Barcode)) {
            var existingVariant = await Repository.FirstOrDefaultAsync(
                                                                       x => (x.Sku     == request.Sku ||
                                                                             x.Barcode == request.Barcode) &&
                                                                            x.Id != request.Id,
                                                                       cancellationToken);

            if (existingVariant != null)
                return ((int)HttpStatusCode.Conflict, "Bu SKU veya barkod ile başka bir varyant zaten var.");
        }

        variant.Sku           = request.Sku           ?? variant.Sku;
        variant.Barcode       = request.Barcode       ?? variant.Barcode;
        variant.PurchasePrice = request.PurchasePrice ?? variant.PurchasePrice;
        variant.SalePrice     = request.SalePrice     ?? variant.SalePrice;
        variant.MinimumStock  = request.MinimumStock  ?? variant.MinimumStock;
        variant.Unit          = request.Unit          ?? variant.Unit;
        variant.Brand         = request.Brand         ?? variant.Brand;
        variant.Guarantee     = request.Guarantee     ?? variant.Guarantee;
        variant.IsActive      = request.IsActive;

        var result = Repository.Update(variant);

        if (result.State != EntityState.Modified)
            return ((int)HttpStatusCode.InternalServerError, "Varyant güncellenirken bir hata oluştu.");

        await Database.SaveChangesAsync(cancellationToken);

        var dto = result.Entity.Adapt<VariantDto>();
        return dto;
    }
}