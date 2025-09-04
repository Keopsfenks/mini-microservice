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

public sealed record CreateCategoryRequest(
    string  Name,
    string? Description,
    string? Color,
    string? Icon,
    Guid?   ParentCategoryId
) : IRequest<Result<CategoryDto>>;

file sealed class Validator : AbstractValidator<CreateCategoryRequest> {
    public Validator() {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Kategori adı boş olamaz.")
            .MaximumLength(100).WithMessage("Kategori adı 100 karakterden uzun olamaz.");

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

internal sealed record CreateCategoryHandler(
    ICatalogRepository<Category> Repository,
    IUnitOfWork                  Database,
    IEventPublisher              EventPublisher
) : IRequestHandler<CreateCategoryRequest, Result<CategoryDto>> {
    public async Task<Result<CategoryDto>> Handle(CreateCategoryRequest request, CancellationToken cancellationToken) {
        var entity = await Repository.AnyAsync(
                                               x => x.Name             == request.Name &&
                                                    x.ParentCategoryId == request.ParentCategoryId,
                                               cancellationToken);

        if (entity)
            return ((int)HttpStatusCode.Conflict, "Bu isimde bir kategori zaten var.");

        var category = new Category(request.Name, request.Description) {
                                                                           Color            = request.Color,
                                                                           Icon             = request.Icon,
                                                                           ParentCategoryId = request.ParentCategoryId
                                                                       };

        var result = await Repository.AddAsync(category, cancellationToken);

        if (result.State != EntityState.Added)
            return ((int)HttpStatusCode.InternalServerError, "Kategori oluşturulamadı.");

        await Database.SaveChangesAsync(cancellationToken);

        // Publish event
        var @event = new CategoryCreatedEvent {
                                                  CategoryId   = result.Entity.Id,
                                                  CategoryName = result.Entity.Name,
                                                  Description  = result.Entity.Description
                                              };

        await EventPublisher.PublishAsync(@event, cancellationToken);

        CategoryDto dto = result.Entity.Adapt<CategoryDto>();
        return dto;
    }
}