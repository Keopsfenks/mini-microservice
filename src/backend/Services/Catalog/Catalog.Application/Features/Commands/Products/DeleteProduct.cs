using System.Net;
using Catalog.Application.Dtos;
using Catalog.Application.Interfaces;
using Catalog.Application.Repositories;
using Catalog.Domain.Database;
using Catalog.Domain.Entities;
using Catalog.Domain.Events;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TS.Result;

namespace Catalog.Application.Features.Commands.Products;

public sealed record DeleteProductRequest(
    Guid Id
) : IRequest<Result<ProductDto>>;

internal sealed record DeleteProductHandler(
    ICatalogRepository<Product> Repository,
    IUnitOfWork                 Database,
    IEventPublisher             EventPublisher
) : IRequestHandler<DeleteProductRequest, Result<ProductDto>> {
    public async Task<Result<ProductDto>> Handle(DeleteProductRequest request, CancellationToken cancellationToken) {
        var entity = await Repository.FirstOrDefaultAsync(x => x.Id == request.Id,
                                                          cancellationToken: cancellationToken);

        if (entity is null)
            return ((int)HttpStatusCode.NotFound, "Ürün bulunamadı.");

        var result = Repository.SoftDelete(entity);

        if (result.State != EntityState.Modified)
            return ((int)HttpStatusCode.InternalServerError, "Ürün silinirken bir hata oluştu.");

        var saveResult = await Database.SaveChangesAsync(cancellationToken);

        if (saveResult <= 0)
            return ((int)HttpStatusCode.InternalServerError, "Ürün silinirken bir hata oluştu.");

        // Publish event
        var @event = new ProductDeletedEvent {
                                                 ProductId   = entity.Id,
                                                 ProductName = entity.Name,
                                                 CategoryId  = entity.CategoryId
                                             };

        await EventPublisher.PublishAsync(@event, cancellationToken);

        ProductDto dto = entity.Adapt<ProductDto>();
        return dto;
    }
}