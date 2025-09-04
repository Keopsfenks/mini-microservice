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
using Microsoft.EntityFrameworkCore;
using TS.Result;

namespace Catalog.Application.Features.Commands.Products;

public sealed record CreateProductRequest(
    string           Name,
    string?          Description,
    Guid?            CategoryId,
    decimal          BasePrice,
    string?          Barcode,
    string?          Brand,
    ProductStatusDto Type
) : IRequest<Result<ProductDto>>;

file sealed class Validator : AbstractValidator<CreateProductRequest> {
    public Validator() {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Ürün adı boş olamaz.")
            .MaximumLength(100).WithMessage("Ürün adı 100 karakterden uzun olamaz.");

        RuleFor(x => x.Description)
            .MaximumLength(500)
            .WithMessage("Ürün açıklaması 500 karakterden uzun olamaz.")
            .When(x => !string.IsNullOrEmpty(x.Description));

        RuleFor(x => x.BasePrice)
            .GreaterThanOrEqualTo(0).WithMessage("Temel fiyat 0'dan küçük olamaz.");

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

internal sealed record CreateProductHandler(
    ICatalogRepository<Product> Repository,
    IUnitOfWork                 Database,
    IEventPublisher             EventPublisher
) : IRequestHandler<CreateProductRequest, Result<ProductDto>> {
    public async Task<Result<ProductDto>> Handle(CreateProductRequest request, CancellationToken cancellationToken) {
        var entity = await Repository.AnyAsync(
                                               x => x.Name == request.Name,
                                               cancellationToken);

        if (entity)
            return ((int)HttpStatusCode.Conflict, "Bu isimde bir ürün zaten var.");

        var product = new Product(request.Name, request.CategoryId) {
                                                                        Description = request.Description,
                                                                        BasePrice   = request.BasePrice,
                                                                        Barcode     = request.Barcode,
                                                                        Brand       = request.Brand,
                                                                        Type = new ProductStatus {
                                                                                   VariantType = request.Type
                                                                                       .VariantType,
                                                                                   Value = request.Type.Value
                                                                               },
                                                                    };

        var result = await Repository.AddAsync(product, cancellationToken);

        if (result.State != EntityState.Added)
            return ((int)HttpStatusCode.InternalServerError, "Ürün oluşturulamadı.");

        await Database.SaveChangesAsync(cancellationToken);

        // Publish event
        var @event = new ProductCreatedEvent {
                                                 ProductId   = result.Entity.Id,
                                                 ProductName = result.Entity.Name,
                                                 CategoryId  = result.Entity.CategoryId,
                                                 BasePrice   = result.Entity.BasePrice,
                                                 Brand       = result.Entity.Brand,
                                                 Barcode     = result.Entity.Barcode
                                             };

        await EventPublisher.PublishAsync(@event, cancellationToken);

        ProductDto dto = result.Entity.Adapt<ProductDto>();
        return dto;
    }
}