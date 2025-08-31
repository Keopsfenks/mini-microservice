using Logger.Infrastructure.Services;
using Logger.Infrastructure.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Logger.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase {
    private readonly IElasticsearchService _elasticsearchService;
    private readonly ISeqService _seqService;

    public HealthController(IElasticsearchService elasticsearchService, ISeqService seqService) {
        _elasticsearchService = elasticsearchService;
        _seqService = seqService;
    }

    [HttpGet]
    public async Task<IActionResult> GetHealth() {
        var elasticsearchHealth = await _elasticsearchService.IsHealthyAsync();
        var seqHealth = await _seqService.IsHealthyAsync();

        var healthStatus = new {
            Status = "Healthy",
            Timestamp = DateTimeOffset.UtcNow,
            Services = new {
                Elasticsearch = elasticsearchHealth ? "Healthy" : "Unhealthy",
                Seq = seqHealth ? "Healthy" : "Unhealthy"
            }
        };

        if (!elasticsearchHealth || !seqHealth) {
            return StatusCode(503, healthStatus);
        }

        return Ok(healthStatus);
    }
}
