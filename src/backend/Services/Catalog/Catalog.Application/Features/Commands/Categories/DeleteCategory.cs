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

namespace Catalog.Application.Features.Commands.Categories;

public sealed record DeleteCategoryRequest(
    Guid Id
) : IRequest<Result<CategoryDto>>;

internal sealed record DeleteCategoryHandler(
    ICatalogRepository<Category> Repository,
    IUnitOfWork                  Database,
    IEventPublisher              EventPublisher
) : IRequestHandler<DeleteCategoryRequest, Result<CategoryDto>> {
    public async Task<Result<CategoryDto>> Handle(DeleteCategoryRequest request, CancellationToken cancellationToken) {
        var entity = await Repository.FirstOrDefaultAsync(x => x.Id == request.Id,
                                                          cancellationToken: cancellationToken);

        if (entity is null)
            return ((int)HttpStatusCode.NotFound, "Kategori bulunamadı.");

        var result = Repository.SoftDelete(entity);

        if (result.State != EntityState.Modified)
            return ((int)HttpStatusCode.InternalServerError, "Kategori silinirken bir hata oluştu.");

        var saveResult = await Database.SaveChangesAsync(cancellationToken);

        if (saveResult <= 0)
            return ((int)HttpStatusCode.InternalServerError, "Kategori silinirken bir hata oluştu.");

        // Publish event
        var @event = new CategoryDeletedEvent {
                                                  CategoryId   = entity.Id,
                                                  CategoryName = entity.Name
                                              };

        await EventPublisher.PublishAsync(@event, cancellationToken);

        CategoryDto dto = entity.Adapt<CategoryDto>();
        return dto;
    }
}