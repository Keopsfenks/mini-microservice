using Logger.Application.Dtos;
using Logger.Application.Features.Commands.CreateLogEntry;
using Logger.Application.Features.Commands.CreateLogFilter;
using Logger.Application.Features.Queries.GetLogEntries;
using Logger.Application.Features.Queries.GetLogFilters;
using Logger.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using LogLevel = Logger.Domain.Enums.LogLevel;

namespace Logger.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LogController : ControllerBase {
    private readonly IMediator _mediator;

    public LogController(IMediator mediator) {
        _mediator = mediator;
    }

    [HttpPost("entries")]
    public async Task<IActionResult> CreateLogEntry([FromBody] CreateLogEntryDto request) {
        var command = new CreateLogEntryRequest(
                                                request.Level,
                                                request.Source,
                                                request.Message,
                                                request.Exception,
                                                request.StackTrace,
                                                request.RequestPath,
                                                request.RequestMethod,
                                                request.UserAgent,
                                                request.IpAddress,
                                                request.UserId,
                                                request.CorrelationId,
                                                request.Properties
                                               );

        var result = await _mediator.Send(command);
        return Ok(result);
    }

    [HttpGet("entries")]
    public async Task<IActionResult> GetLogEntries([FromQuery] LogLevel?       level         = null,
                                                   [FromQuery] LogSource?      source        = null,
                                                   [FromQuery] string?         messageFilter = null,
                                                   [FromQuery] DateTimeOffset? startDate     = null,
                                                   [FromQuery] DateTimeOffset? endDate       = null,
                                                   [FromQuery] string?         userId        = null,
                                                   [FromQuery] string?         correlationId = null,
                                                   [FromQuery] int             page          = 1,
                                                   [FromQuery] int             pageSize      = 50
    ) {
        var query = new GetLogEntriesRequest(
                                             level,
                                             source,
                                             messageFilter,
                                             startDate,
                                             endDate,
                                             userId,
                                             correlationId,
                                             page,
                                             pageSize
                                            );

        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpPost("filters")]
    public async Task<IActionResult> CreateLogFilter([FromBody] CreateLogFilterRequest request) {
        var result = await _mediator.Send(request);
        return Ok(result);
    }

    [HttpGet("filters")]
    public async Task<IActionResult> GetLogFilters([FromQuery] string? userId = null) {
        var query  = new GetLogFiltersRequest(userId);
        var result = await _mediator.Send(query);
        return Ok(result);
    }
}