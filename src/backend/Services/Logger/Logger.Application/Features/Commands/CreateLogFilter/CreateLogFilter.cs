using System.Net;
using Logger.Application.Dtos;
using Logger.Application.Repositories;
using Logger.Domain.Database;
using Logger.Domain.Entities;
using FluentValidation;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TS.Result;

namespace Logger.Application.Features.Commands.CreateLogFilter;

public sealed record CreateLogFilterRequest(
    string          Name,
    string          Description,
    string?         LevelFilter   = null,
    string?         SourceFilter  = null,
    string?         MessageFilter = null,
    DateTimeOffset? StartDate     = null,
    DateTimeOffset? EndDate       = null,
    string?         UserId        = null,
    bool            IsDefault     = false
) : IRequest<Result<LogFilterDto>>;

file sealed class Validator : AbstractValidator<CreateLogFilterRequest> {
    public Validator() {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Filtre adı boş olamaz.")
            .MaximumLength(100).WithMessage("Filtre adı 100 karakterden uzun olamaz.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Filtre açıklaması boş olamaz.")
            .MaximumLength(500).WithMessage("Filtre açıklaması 500 karakterden uzun olamaz.");

        RuleFor(x => x.LevelFilter)
            .MaximumLength(50)
            .WithMessage("Seviye filtresi 50 karakterden uzun olamaz.")
            .When(x => !string.IsNullOrEmpty(x.LevelFilter));

        RuleFor(x => x.SourceFilter)
            .MaximumLength(50)
            .WithMessage("Kaynak filtresi 50 karakterden uzun olamaz.")
            .When(x => !string.IsNullOrEmpty(x.SourceFilter));

        RuleFor(x => x.MessageFilter)
            .MaximumLength(200)
            .WithMessage("Mesaj filtresi 200 karakterden uzun olamaz.")
            .When(x => !string.IsNullOrEmpty(x.MessageFilter));
    }
}

internal sealed record CreateLogFilterHandler(
    ILoggerRepository<LogFilter> Repository,
    IUnitOfWork                  Database
) : IRequestHandler<CreateLogFilterRequest, Result<LogFilterDto>> {
    public async Task<Result<LogFilterDto>>
        Handle(CreateLogFilterRequest request, CancellationToken cancellationToken) {
        var existingFilter = await Repository.AnyAsync(
                                                       x => x.Name == request.Name && x.UserId == request.UserId,
                                                       cancellationToken);

        if (existingFilter)
            return ((int)HttpStatusCode.Conflict, "Bu isimde bir filtre zaten var.");

        var logFilter = new LogFilter(request.Name, request.Description) {
                                                                             LevelFilter   = request.LevelFilter,
                                                                             SourceFilter  = request.SourceFilter,
                                                                             MessageFilter = request.MessageFilter,
                                                                             StartDate     = request.StartDate,
                                                                             EndDate       = request.EndDate,
                                                                             UserId        = request.UserId,
                                                                             IsDefault     = request.IsDefault
                                                                         };

        var result = await Repository.AddAsync(logFilter, cancellationToken);

        if (result.State != EntityState.Added)
            return ((int)HttpStatusCode.InternalServerError, "Log filtresi oluşturulamadı.");

        await Database.SaveChangesAsync(cancellationToken);

        LogFilterDto dto = result.Entity.Adapt<LogFilterDto>();
        return dto;
    }
}