using Logger.Application.Dtos;
using Logger.Application.Repositories;
using Logger.Domain.Entities;
using Logger.Domain.Enums;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Logger.Application.Features.Queries.GetLogEntries;

public sealed record GetLogEntriesRequest(
    LogLevel?       Level         = null,
    LogSource?      Source        = null,
    string?         MessageFilter = null,
    DateTimeOffset? StartDate     = null,
    DateTimeOffset? EndDate       = null,
    string?         UserId        = null,
    string?         CorrelationId = null,
    int             Page          = 1,
    int             PageSize      = 50
) : IRequest<IQueryable<LogEntryDto>>;

internal sealed record GetLogEntriesHandler(
    ILoggerRepository<LogEntry> Repository
) : IRequestHandler<GetLogEntriesRequest, IQueryable<LogEntryDto>> {
    public Task<IQueryable<LogEntryDto>> Handle(GetLogEntriesRequest request, CancellationToken cancellationToken) {
        var query = Repository.GetAll()
            .Where(x => !x.IsDeleted);

        if (request.Level.HasValue)
            query = query.Where(x => x.Level == request.Level.Value);

        if (request.Source.HasValue)
            query = query.Where(x => x.Source == request.Source.Value);

        if (!string.IsNullOrEmpty(request.MessageFilter))
            query = query.Where(x => x.Message.Contains(request.MessageFilter));

        if (request.StartDate.HasValue)
            query = query.Where(x => x.Timestamp >= request.StartDate.Value);

        if (request.EndDate.HasValue)
            query = query.Where(x => x.Timestamp <= request.EndDate.Value);

        if (!string.IsNullOrEmpty(request.UserId))
            query = query.Where(x => x.UserId == request.UserId);

        if (!string.IsNullOrEmpty(request.CorrelationId))
            query = query.Where(x => x.CorrelationId == request.CorrelationId);

        query = query.OrderByDescending(x => x.Timestamp);

        var response = query.Select(x => x.Adapt<LogEntryDto>());

        return Task.FromResult(response);
    }
}