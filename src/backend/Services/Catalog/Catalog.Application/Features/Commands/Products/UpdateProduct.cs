using System.Net;
using Catalog.Application.Dtos;
using Catalog.Application.Interfaces;
using Catalog.Application.Repositories;
using Catalog.Domain.Database;
using Catalog.Domain.Entities;
using Catalog.Domain.Events;
using FluentValidation;
using Mapster;
using MediatR;
using TS.Result;

namespace Catalog.Application.Features.Commands.Products;

public sealed record UpdateProductRequest(
    Guid              Id,
    string?           Name,
    string?           Description,
    Guid?             CategoryId,
    decimal?          BasePrice,
    string?           Barcode,
    string?           Brand,
    ProductStatusDto? Type,
    bool              IsActive = true
) : IRequest<Result<ProductDto>>;

file sealed class Validator : AbstractValidator<UpdateProductRequest> {
    public Validator() {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Ürün adı boş olamaz.")
            .MaximumLength(100).WithMessage("Ürün adı 100 karakterden uzun olamaz.")
            .When(x => !string.IsNullOrEmpty(x.Name));

        RuleFor(x => x.Description)
            .MaximumLength(500)
            .WithMessage("Ürün açıklaması 500 karakterden uzun olamaz.")
            .When(x => !string.IsNullOrEmpty(x.Description));

        RuleFor(x => x.BasePrice)
            .GreaterThanOrEqualTo(0).WithMessage("Temel fiyat 0'dan küçük olamaz.")
            .When(x => x.BasePrice.HasValue);

        RuleFor(x => x.Barcode)
            .MaximumLength(50)
            .WithMessage("Barkod 50 karakterden uzun olamaz.")
            .When(x => !string.IsNullOrEmpty(x.Barcode));

        RuleFor(x => x.Brand)
            .MaximumLength(100)
            .WithMessage("Marka adı 100 karakterden uzun olamaz.")
            .When(x => !string.IsNullOrEmpty(x.Brand));
    }
}

internal sealed class UpdateProductHandler(
    ICatalogRepository<Product> repository,
    IUnitOfWork                 database,
    IEventPublisher             eventPublisher
) : IRequestHandler<UpdateProductRequest, Result<ProductDto>> {
    public async Task<Result<ProductDto>> Handle(UpdateProductRequest request, CancellationToken cancellationToken) {
        Product? product = await repository.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

        if (product is null)
            return ((int)HttpStatusCode.NotFound, "Ürün bulunamadı.");

        product.Name        = request.Name        ?? product.Name;
        product.Description = request.Description ?? product.Description;
        product.CategoryId  = request.CategoryId  ?? product.CategoryId;
        product.BasePrice   = request.BasePrice   ?? product.BasePrice;
        product.Barcode     = request.Barcode     ?? product.Barcode;
        product.Brand       = request.Brand       ?? product.Brand;
        product.IsActive    = request.IsActive;

        if (request.Type != null) {
            product.Type = new ProductStatus {
                                                 VariantType = request.Type.VariantType,
                                                 Value       = request.Type.Value
                                             };
        }

        var result = repository.Update(product);

        if (!result.IsKeySet)
            return ((int)HttpStatusCode.InternalServerError, "Ürün güncellenemedi.");

        await database.SaveChangesAsync(cancellationToken);

        // Publish event
        var @event = new ProductUpdatedEvent {
                                                 ProductId   = result.Entity.Id,
                                                 ProductName = result.Entity.Name,
                                                 CategoryId  = result.Entity.CategoryId,
                                                 BasePrice   = result.Entity.BasePrice,
                                                 Brand       = result.Entity.Brand,
                                                 Barcode     = result.Entity.Barcode,
                                                 Changes = new Dictionary<string, object> {
                                                               ["Name"] = request.Name ??
                                                                   result.Entity.Name,
                                                               ["Description"] = request.Description ??
                                                                   result.Entity.Description,
                                                               ["CategoryId"] = request.CategoryId ??
                                                                   result.Entity.CategoryId,
                                                               ["BasePrice"] = request.BasePrice ??
                                                                   result.Entity.BasePrice,
                                                               ["Brand"] = request.Brand ??
                                                                   result.Entity.Brand,
                                                               ["Barcode"] = request.Barcode ??
                                                                   result.Entity.Barcode
                                                           }
                                             };

        await eventPublisher.PublishAsync(@event, cancellationToken);

        ProductDto dto = result.Entity.Adapt<ProductDto>();
        return dto;
    }
}