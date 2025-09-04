using System.Security.Claims;
using Auth.Domain.Entities;
using MassTransit;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Shared.Contracts.Events;

namespace Auth.Infrastructure.Services;

public interface IRoleAndPolicySeeder {
    Task SeedAsync();
}

public sealed class RoleAndPolicySeeder : IRoleAndPolicySeeder {
    private readonly RoleManager<Role>            _roleManager;
    private readonly UserManager<User>            _userManager;
    private readonly ILogger<RoleAndPolicySeeder> _logger;
    private readonly IPublishEndpoint             _publishEndpoint;

    public RoleAndPolicySeeder(RoleManager<Role>            roleManager,
                               UserManager<User>            userManager,
                               ILogger<RoleAndPolicySeeder> logger,
                               IPublishEndpoint             publishEndpoint
    ) {
        _roleManager     = roleManager;
        _userManager     = userManager;
        _logger          = logger;
        _publishEndpoint = publishEndpoint;
    }

    public async Task SeedAsync() {
        await SeedRolesAsync();
        await SeedPoliciesAsync();
        await SeedUsersAsync();
    }

    private async Task SeedRolesAsync() {
        var roles = new[] { "admin", "mod", "user" };

        foreach (var roleName in roles) {
            if (!await _roleManager.RoleExistsAsync(roleName)) {
                var role   = new Role { Name = roleName, NormalizedName = roleName.ToUpper() };
                var result = await _roleManager.CreateAsync(role);

                if (result.Succeeded) {
                    _logger.LogInformation("Role '{RoleName}' created successfully", roleName);
                }
                else {
                    _logger.LogError("Failed to create role '{RoleName}': {Errors}",
                                     roleName, string.Join(", ", result.Errors.Select(e => e.Description)));
                }
            }
        }
    }

    private async Task SeedPoliciesAsync() {
        await AddPolicyClaimsToRole("admin", new[] { "get", "update", "create", "delete" });

        await AddPolicyClaimsToRole("mod", new[] { "get", "update", "create" });

        await AddPolicyClaimsToRole("user", new[] { "get" });
    }

    private async Task AddPolicyClaimsToRole(string roleName, string[] policies) {
        var role = await _roleManager.FindByNameAsync(roleName);
        if (role == null) {
            _logger.LogWarning("Role '{RoleName}' not found", roleName);
            return;
        }

        var existingClaims = await _roleManager.GetClaimsAsync(role);

        foreach (var policy in policies) {
            var policyClaim = new Claim("Policy", policy);

            // Eğer bu claim zaten yoksa ekle
            if (!existingClaims.Any(c => c.Type == "Policy" && c.Value == policy)) {
                var result = await _roleManager.AddClaimAsync(role, policyClaim);

                if (result.Succeeded) {
                    _logger.LogInformation("Policy '{Policy}' added to role '{RoleName}'", policy, roleName);
                }
                else {
                    _logger.LogError("Failed to add policy '{Policy}' to role '{RoleName}': {Errors}",
                                     policy, roleName, string.Join(", ", result.Errors.Select(e => e.Description)));
                }
            }
        }
    }

    private async Task SeedUsersAsync() {
        var defaultUsers = new[] {
                                     new {
                                             Email    = "admin@kayra.com", Password = "Admin123!", FirstName = "Admin",
                                             LastName = "User", Role                = "admin"
                                         },
                                     new {
                                             Email    = "mod@kayra.com", Password = "Mod123!", FirstName = "Moderator",
                                             LastName = "User", Role              = "mod"
                                         },
                                     new {
                                             Email    = "user@kayra.com", Password = "User123!", FirstName = "Regular",
                                             LastName = "User", Role               = "user"
                                         }
                                 };

        foreach (var userData in defaultUsers) {
            var existingUser = await _userManager.FindByEmailAsync(userData.Email);
            if (existingUser == null) {
                var user = new User {
                                        UserName       = userData.Email,
                                        Email          = userData.Email,
                                        FirstName      = userData.FirstName,
                                        LastName       = userData.LastName,
                                        CreateAt       = DateTimeOffset.UtcNow,
                                        EmailConfirmed = true
                                    };

                var result = await _userManager.CreateAsync(user, userData.Password);

                if (result.Succeeded) {
                    var roleResult = await _userManager.AddToRoleAsync(user, userData.Role);

                    if (roleResult.Succeeded) {
                        _logger.LogInformation("Default user '{Email}' created successfully with role '{Role}'",
                                               userData.Email, userData.Role);
                    }
                    else {
                        _logger.LogError("Failed to assign role '{Role}' to user '{Email}': {Errors}",
                                         userData.Role, userData.Email,
                                         string.Join(", ", roleResult.Errors.Select(e => e.Description)));
                    }

                    await _publishEndpoint.Publish(new UserRegisteredEvent {
                                                                               UserId       = user.Id,
                                                                               Email        = user.Email,
                                                                               UserName     = user.UserName,
                                                                               RegisteredAt = DateTime.UtcNow
                                                                           });
                }
                else {
                    _logger.LogError("Failed to create default user '{Email}': {Errors}",
                                     userData.Email, string.Join(", ", result.Errors.Select(e => e.Description)));
                }
            }
            else {
                _logger.LogInformation("Default user '{Email}' already exists", userData.Email);
            }
        }
    }
}