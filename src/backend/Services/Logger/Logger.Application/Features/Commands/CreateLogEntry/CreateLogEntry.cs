using System.Net;
using Logger.Application.Dtos;
using Logger.Application.Repositories;
using Logger.Domain.Database;
using Logger.Domain.Entities;
using Logger.Domain.Enums;
using FluentValidation;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TS.Result;

namespace Logger.Application.Features.Commands.CreateLogEntry;

public sealed record CreateLogEntryRequest(
    LogLevel                    Level,
    LogSource                   Source,
    string                      Message,
    string?                     Exception     = null,
    string?                     StackTrace    = null,
    string?                     RequestPath   = null,
    string?                     RequestMethod = null,
    string?                     UserAgent     = null,
    string?                     IpAddress     = null,
    string?                     UserId        = null,
    string?                     CorrelationId = null,
    Dictionary<string, object>? Properties    = null
) : IRequest<Result<LogEntryDto>>;

file sealed class Validator : AbstractValidator<CreateLogEntryRequest> {
    public Validator() {
        RuleFor(x => x.Message)
            .NotEmpty().WithMessage("Log mesajı boş olamaz.")
            .MaximumLength(2000).WithMessage("Log mesajı 2000 karakterden uzun olamaz.");

        RuleFor(x => x.Exception)
            .MaximumLength(5000)
            .WithMessage("Exception mesajı 5000 karakterden uzun olamaz.")
            .When(x => !string.IsNullOrEmpty(x.Exception));

        RuleFor(x => x.StackTrace)
            .MaximumLength(10000)
            .WithMessage("Stack trace 10000 karakterden uzun olamaz.")
            .When(x => !string.IsNullOrEmpty(x.StackTrace));

        RuleFor(x => x.RequestPath)
            .MaximumLength(500)
            .WithMessage("Request path 500 karakterden uzun olamaz.")
            .When(x => !string.IsNullOrEmpty(x.RequestPath));

        RuleFor(x => x.RequestMethod)
            .MaximumLength(10)
            .WithMessage("Request method 10 karakterden uzun olamaz.")
            .When(x => !string.IsNullOrEmpty(x.RequestMethod));

        RuleFor(x => x.UserAgent)
            .MaximumLength(500)
            .WithMessage("User agent 500 karakterden uzun olamaz.")
            .When(x => !string.IsNullOrEmpty(x.UserAgent));

        RuleFor(x => x.IpAddress)
            .MaximumLength(45)
            .WithMessage("IP adresi 45 karakterden uzun olamaz.")
            .When(x => !string.IsNullOrEmpty(x.IpAddress));
    }
}

internal sealed record CreateLogEntryHandler(
    ILoggerRepository<LogEntry> Repository,
    IUnitOfWork                 Database
) : IRequestHandler<CreateLogEntryRequest, Result<LogEntryDto>> {
    public async Task<Result<LogEntryDto>> Handle(CreateLogEntryRequest request, CancellationToken cancellationToken) {
        var logEntry = new LogEntry(request.Level, request.Source, request.Message) {
                               Exception     = request.Exception,
                               StackTrace    = request.StackTrace,
                               RequestPath   = request.RequestPath,
                               RequestMethod = request.RequestMethod,
                               UserAgent     = request.UserAgent,
                               IpAddress     = request.IpAddress,
                               UserId        = request.UserId,
                               CorrelationId = request.CorrelationId,
                               Properties    = request.Properties
                           };

        var result = await Repository.AddAsync(logEntry, cancellationToken);

        if (result.State != EntityState.Added)
            return ((int)HttpStatusCode.InternalServerError, "Log kaydı oluşturulamadı.");

        await Database.SaveChangesAsync(cancellationToken);

        LogEntryDto dto = result.Entity.Adapt<LogEntryDto>();
        return dto;
    }
}