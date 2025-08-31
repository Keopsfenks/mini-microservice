using Logger.Application.Dtos;
using Logger.Application.Repositories;
using Logger.Domain.Entities;
using Mapster;
using MediatR;

namespace Logger.Application.Features.Queries.GetLogFilters;

public sealed record GetLogFiltersRequest(
    string? UserId = null
) : IRequest<IQueryable<LogFilterDto>>;

internal sealed record GetLogFiltersHandler(
    ILoggerRepository<LogFilter> Repository
) : IRequestHandler<GetLogFiltersRequest, IQueryable<LogFilterDto>> {
    public Task<IQueryable<LogFilterDto>> Handle(GetLogFiltersRequest request, CancellationToken cancellationToken) {
        var query = Repository.GetAll()
            .Where(x => !x.IsDeleted);

        if (!string.IsNullOrEmpty(request.UserId))
            query = query.Where(x => x.UserId == request.UserId);

        query = query.OrderBy(x => x.Name);
        var response = query.Select(x => x.Adapt<LogFilterDto>());

        return Task.FromResult(response);
    }
}