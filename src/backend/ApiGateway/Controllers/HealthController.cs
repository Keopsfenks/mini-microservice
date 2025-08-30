using Microsoft.AspNetCore.Mvc;

namespace ApiGateway.Controllers;

[ApiController]
[Route("[controller]")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new { 
            message = "API Gateway is running!", 
            service = "API Gateway", 
            timestamp = DateTime.UtcNow,
            status = "Healthy"
        });
    }
}
