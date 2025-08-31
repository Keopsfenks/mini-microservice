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

public sealed record CreateVariantRequest(
    Guid    ProductId,
    string  Sku,
    string  Barcode,
    decimal PurchasePrice,
    decimal SalePrice,
    decimal MinimumStock,
    string  Unit,
    string  Brand,
    int     Guarantee,
    decimal InitialStock
) : IRequest<Result<VariantDto>>;

file sealed class Validator : AbstractValidator<CreateVariantRequest> {
    public Validator() {
        RuleFor(x => x.ProductId)
            .NotEmpty().WithMessage("Ürün ID boş olamaz.");

        RuleFor(x => x.Sku)
            .NotEmpty().WithMessage("SKU boş olamaz.")
            .MaximumLength(50).WithMessage("SKU 50 karakterden uzun olamaz.");

        RuleFor(x => x.Barcode)
            .MaximumLength(50).WithMessage("Barkod 50 karakterden uzun olamaz.");

        RuleFor(x => x.PurchasePrice)
            .GreaterThanOrEqualTo(0).WithMessage("Alış fiyatı 0'dan küçük olamaz.");

        RuleFor(x => x.SalePrice)
            .GreaterThanOrEqualTo(0).WithMessage("Satış fiyatı 0'dan küçük olamaz.");

        RuleFor(x => x.MinimumStock)
            .GreaterThanOrEqualTo(0).WithMessage("Minimum stok 0'dan küçük olamaz.");

        RuleFor(x => x.Unit)
            .NotEmpty().WithMessage("Birim boş olamaz.")
            .MaximumLength(20).WithMessage("Birim 20 karakterden uzun olamaz.");

        RuleFor(x => x.Brand)
            .MaximumLength(100).WithMessage("Marka 100 karakterden uzun olamaz.");

        RuleFor(x => x.Guarantee)
            .GreaterThanOrEqualTo(0).WithMessage("Garanti süresi 0'dan küçük olamaz.");

        RuleFor(x => x.InitialStock)
            .GreaterThanOrEqualTo(0).WithMessage("Başlangıç stoku 0'dan küçük olamaz.");
    }
}

internal sealed record CreateVariantHandler(
    ICatalogRepository<Variant> Repository,
    IUnitOfWork                Database
) : IRequestHandler<CreateVariantRequest, Result<VariantDto>> {
    public async Task<Result<VariantDto>> Handle(CreateVariantRequest request, CancellationToken cancellationToken) {
        var entity = await Repository.AnyAsync(
                                               x => x.Sku == request.Sku || x.Barcode == request.Barcode,
                                               cancellationToken);

        if (entity)
            return ((int)HttpStatusCode.Conflict, "Bu SKU veya barkod ile bir varyant zaten var.");

        var variant = new Variant {
                                      ProductId     = request.ProductId,
                                      Sku           = request.Sku,
                                      Barcode       = request.Barcode,
                                      PurchasePrice = request.PurchasePrice,
                                      SalePrice     = request.SalePrice,
                                      MinimumStock  = request.MinimumStock,
                                      Unit          = request.Unit,
                                      Brand         = request.Brand,
                                      Guarantee     = request.Guarantee
                                  };

        // Stok durumunu ayarla
        variant.UpdateStock(request.InitialStock);

        var result = await Repository.AddAsync(variant, cancellationToken);

        if (result.State != EntityState.Added)
            return ((int)HttpStatusCode.InternalServerError, "Varyant oluşturulamadı.");

        await Database.SaveChangesAsync(cancellationToken);

        VariantDto dto = result.Entity.Adapt<VariantDto>();
        return dto;
    }
}