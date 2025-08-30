using Microsoft.AspNetCore.Mvc;

namespace Logger.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class LoggerController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new { message = "Logger API is running!", service = "Logger", timestamp = DateTime.UtcNow });
    }

    [HttpGet("health")]
    public IActionResult Health()
    {
        return Ok(new { status = "Healthy", service = "Logger API" });
    }
}
