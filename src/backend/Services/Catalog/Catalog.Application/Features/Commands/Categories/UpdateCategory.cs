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

namespace Catalog.Application.Features.Commands.Categories;

public sealed record UpdateCategoryRequest(
    Guid    Id,
    string? Name,
    string? Description,
    string? Color,
    string? Icon,
    Guid?   ParentCategoryId,
    bool    IsActive = true
) : IRequest<Result<CategoryDto>>;

file sealed class Validator : AbstractValidator<UpdateCategoryRequest> {
    public Validator() {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Kategori adı boş olamaz.")
            .MaximumLength(100).WithMessage("Kategori adı 100 karakterden uzun olamaz.")
            .When(x => !string.IsNullOrEmpty(x.Name));

        RuleFor(x => x.Description)
            .MaximumLength(500)
            .WithMessage("Kategori açıklaması 500 karakterden uzun olamaz.")
            .When(x => !string.IsNullOrEmpty(x.Description));

        RuleFor(x => x.Color)
            .MaximumLength(20)
            .WithMessage("Renk kodu 20 karakterden uzun olamaz.")
            .When(x => !string.IsNullOrEmpty(x.Color));

        RuleFor(x => x.Icon)
            .MaximumLength(50)
            .WithMessage("İkon adı 50 karakterden uzun olamaz.")
            .When(x => !string.IsNullOrEmpty(x.Icon));
    }
}

internal sealed class UpdateCategoryHandler(
    ICatalogRepository<Category> repository,
    IUnitOfWork                  database,
    IEventPublisher              eventPublisher
) : IRequestHandler<UpdateCategoryRequest, Result<CategoryDto>> {
    public async Task<Result<CategoryDto>> Handle(UpdateCategoryRequest request, CancellationToken cancellationToken) {
        Category? category = await repository.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

        if (category is null)
            return ((int)HttpStatusCode.NotFound, "Kategori bulunamadı.");

        category.Name             = request.Name             ?? category.Name;
        category.Description      = request.Description      ?? category.Description;
        category.Color            = request.Color            ?? category.Color;
        category.Icon             = request.Icon             ?? category.Icon;
        category.ParentCategoryId = request.ParentCategoryId ?? category.ParentCategoryId;
        category.IsActive         = request.IsActive;

        var result = repository.Update(category);

        if (result.State != EntityState.Modified)
            return ((int)HttpStatusCode.InternalServerError, "Kategori güncellenemedi.");

        await database.SaveChangesAsync(cancellationToken);

        // Publish event
        var @event = new CategoryUpdatedEvent {
                                                  CategoryId   = result.Entity.Id,
                                                  CategoryName = result.Entity.Name,
                                                  Description  = result.Entity.Description,
                                                  Changes = new Dictionary<string, object> {
                                                                ["Name"] = request.Name ??
                                                                    result.Entity.Name,
                                                                ["Description"] = request.Description ??
                                                                    result.Entity.Description,
                                                                ["Color"] = request.Color ??
                                                                    result.Entity.Color,
                                                                ["Icon"] = request.Icon ??
                                                                    result.Entity.Icon,
                                                                ["ParentCategoryId"] = request.ParentCategoryId ??
                                                                    result.Entity.ParentCategoryId
                                                            }
                                              };

        await eventPublisher.PublishAsync(@event, cancellationToken);

        CategoryDto dto = result.Entity.Adapt<CategoryDto>();
        return dto;
    }
}