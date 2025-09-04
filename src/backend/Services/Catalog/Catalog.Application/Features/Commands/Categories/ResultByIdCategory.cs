using System.Net;
using Catalog.Application.Dtos;
using Catalog.Application.Repositories;
using Catalog.Domain.Entities;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TS.Result;

namespace Catalog.Application.Features.Commands.Categories;

public sealed record ResultByIdCategory(
    Guid Id
)
    : IRequest<Result<CategoryDto>>;

internal sealed record ResultByIdCategoryHandler(
    ICatalogRepository<Category> CategoryRepository
)
    : IRequestHandler<ResultByIdCategory, Result<CategoryDto>> {
    public async Task<Result<CategoryDto>> Handle(ResultByIdCategory request, CancellationToken cancellationToken) {
        Category? category
            = await CategoryRepository.Where(x => x.Id == request.Id).Include(x => x.ParentCategory)
                  .FirstOrDefaultAsync(cancellationToken);

        if (category is null)
            return ((int)HttpStatusCode.NotFound, "Kategori bulunamadı.");

        CategoryDto dto = category.Adapt<CategoryDto>();
        return dto;
    }
}