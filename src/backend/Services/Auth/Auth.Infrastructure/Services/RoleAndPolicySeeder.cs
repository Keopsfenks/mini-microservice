using Auth.Application.Repositories;
using Auth.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace Auth.Infrastructure.Services;

/// <summary>
/// Role ve Policy verilerini seed eden servis.
/// </summary>
internal sealed class RoleAndPolicySeeder(
    RoleManager<Role> roleManager,
    IAuthRepository<Policy> policyRepository,
    ILogger<RoleAndPolicySeeder> logger
) {
    public async Task SeedAsync(CancellationToken cancellationToken = default) {
        await SeedRolesAsync(cancellationToken);
        await SeedPoliciesAsync(cancellationToken);
    }

    private async Task SeedRolesAsync(CancellationToken cancellationToken = default) {
        var roles = new[] {
            new { Name = "admin", Description = "Sistem yöneticisi - Tüm yetkilere sahip" },
            new { Name = "mod", Description = "Moderatör - Okuma, güncelleme ve oluşturma yetkisi" },
            new { Name = "user", Description = "Kullanıcı - Sadece okuma yetkisi" }
        };

        foreach (var roleInfo in roles) {
            if (!await roleManager.RoleExistsAsync(roleInfo.Name)) {
                var role = new Role {
                    Name = roleInfo.Name,
                    NormalizedName = roleInfo.Name.ToUpperInvariant(),
                    Description = roleInfo.Description,
                    IsActive = true,
                    CreatedAt = DateTimeOffset.UtcNow,
                    CreatedBy = Guid.Empty // System
                };

                var result = await roleManager.CreateAsync(role);
                if (result.Succeeded) {
                    logger.LogInformation("Role '{RoleName}' başarıyla oluşturuldu", roleInfo.Name);
                } else {
                    logger.LogError("Role '{RoleName}' oluşturulamadı: {Errors}", 
                        roleInfo.Name, string.Join(", ", result.Errors.Select(e => e.Description)));
                }
            }
        }
    }

    private async Task SeedPoliciesAsync(CancellationToken cancellationToken = default) {
        var adminRole = await roleManager.FindByNameAsync("admin");
        var modRole = await roleManager.FindByNameAsync("mod");
        var userRole = await roleManager.FindByNameAsync("user");

        if (adminRole == null || modRole == null || userRole == null) {
            logger.LogError("Roller bulunamadı, policy seeding atlanıyor");
            return;
        }

        var policiesConfig = new[] {
            // Admin policies - all permissions
            new { RoleId = adminRole.Id, Name = "get", Resource = "*", Action = "Read" },
            new { RoleId = adminRole.Id, Name = "update", Resource = "*", Action = "Update" },
            new { RoleId = adminRole.Id, Name = "create", Resource = "*", Action = "Create" },
            new { RoleId = adminRole.Id, Name = "delete", Resource = "*", Action = "Delete" },
            
            // Mod policies - get, update, create
            new { RoleId = modRole.Id, Name = "get", Resource = "*", Action = "Read" },
            new { RoleId = modRole.Id, Name = "update", Resource = "*", Action = "Update" },
            new { RoleId = modRole.Id, Name = "create", Resource = "*", Action = "Create" },
            
            // User policies - only get
            new { RoleId = userRole.Id, Name = "get", Resource = "*", Action = "Read" }
        };

        foreach (var policyInfo in policiesConfig) {
            var existingPolicy = await policyRepository.FirstOrDefaultAsync(
                p => p.RoleId == policyInfo.RoleId && p.Name == policyInfo.Name,
                cancellationToken
            );

            if (existingPolicy == null) {
                var policy = new Policy {
                    Name = policyInfo.Name,
                    Resource = policyInfo.Resource,
                    Action = policyInfo.Action,
                    RoleId = policyInfo.RoleId
                };

                await policyRepository.AddAsync(policy, cancellationToken);
                logger.LogInformation("Policy '{PolicyName}' role '{RoleId}' için oluşturuldu", 
                    policyInfo.Name, policyInfo.RoleId);
            }
        }
    }
}
