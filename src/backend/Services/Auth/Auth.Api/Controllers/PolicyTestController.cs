using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Auth.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PolicyTestController : ControllerBase {
    [HttpGet("get-data")]
    [Authorize(Policy = "GetPolicy")]
    public IActionResult GetData() {
        var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
        var userRoles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();

        return Ok(new {
                          message   = "GET operation successful - you have 'get' policy",
                          data      = "Some sensitive data that requires get policy",
                          userEmail = userEmail,
                          userRoles = userRoles,
                          timestamp = DateTime.UtcNow
                      });
    }

    [HttpPost("create-data")]
    [Authorize(Policy = "CreatePolicy")]
    public IActionResult CreateData([FromBody] CreateDataRequest request) {
        var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
        var userRoles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();

        return Ok(new {
                          message     = "CREATE operation successful - you have 'create' policy",
                          createdData = request.Data,
                          userEmail   = userEmail,
                          userRoles   = userRoles,
                          timestamp   = DateTime.UtcNow
                      });
    }

    [HttpPut("update-data")]
    [Authorize(Policy = "UpdatePolicy")]
    public IActionResult UpdateData([FromBody] UpdateDataRequest request) {
        var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
        var userRoles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();

        return Ok(new {
                          message     = "UPDATE operation successful - you have 'update' policy",
                          updatedData = request.Data,
                          userEmail   = userEmail,
                          userRoles   = userRoles,
                          timestamp   = DateTime.UtcNow
                      });
    }

    [HttpDelete("delete-data/")]
    [Authorize(Policy = "DeletePolicy")]
    public IActionResult DeleteData() {
        var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
        var userRoles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();

        return Ok(new {
                          message   = "DELETE operation successful - you have 'delete' policy",
                          userEmail = userEmail,
                          userRoles = userRoles,
                          timestamp = DateTime.UtcNow
                      });
    }

    [HttpGet("admin-only")]
    [Authorize(Policy = "AdminOnly")]
    public IActionResult AdminOnlyEndpoint() {
        var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;

        return Ok(new {
                          message   = "ADMIN ONLY endpoint - you have admin role",
                          userEmail = userEmail,
                          timestamp = DateTime.UtcNow
                      });
    }

    [HttpGet("moderator-or-admin")]
    [Authorize(Policy = "ModeratorOrAdmin")]
    public IActionResult ModeratorOrAdminEndpoint() {
        var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
        var userRoles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();

        return Ok(new {
                          message   = "MODERATOR OR ADMIN endpoint - you have mod or admin role",
                          userEmail = userEmail,
                          userRoles = userRoles,
                          timestamp = DateTime.UtcNow
                      });
    }

    [HttpGet("user-policies")]
    public IActionResult GetUserPolicies() {
        var userId       = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var userEmail    = User.FindFirst(ClaimTypes.Email)?.Value;
        var userRoles    = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
        var userPolicies = User.FindAll("Policy").Select(c => c.Value).ToList();

        return Ok(new {
                          userId   = userId,
                          email    = userEmail,
                          roles    = userRoles,
                          policies = userPolicies,
                          policyPermissions = new {
                                                      canGet    = userPolicies.Contains("get"),
                                                      canCreate = userPolicies.Contains("create"),
                                                      canUpdate = userPolicies.Contains("update"),
                                                      canDelete = userPolicies.Contains("delete")
                                                  }
                      });
    }
}

public class CreateDataRequest {
    public string Data { get; set; } = string.Empty;
}

public class UpdateDataRequest {
    public string Data { get; set; } = string.Empty;
}