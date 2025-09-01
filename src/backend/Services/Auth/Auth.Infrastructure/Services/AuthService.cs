using Auth.Application.Repositories;
using Auth.Application.Services;
using Auth.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Auth.Infrastructure.Services;

/// <summary>
/// Authentication işlemleri servisi.
/// </summary>
internal sealed class AuthService(
    UserManager<User>       userManager,
    SignInManager<User>     signInManager,
    IAuthRepository<Role>   roleRepository,
    IAuthRepository<Policy> policyRepository,
    IJwtProvider            jwtProvider
) : IAuthService {
    public async Task<User?> ValidateUserAsync(string            userNameOrEmail,
                                               string            password,
                                               CancellationToken cancellationToken = default
    ) {
        var user = await userManager.Users
                       .FirstOrDefaultAsync(p => p.Email == userNameOrEmail || p.UserName == userNameOrEmail,
                                            cancellationToken);

        if (user is null) return null;

        var signInResult = await signInManager.CheckPasswordSignInAsync(user, password, true);

        return signInResult.Succeeded ? user : null;
    }

    public async Task<User> CreateUserAsync(string            email,
                                            string            userName,
                                            string            firstName,
                                            string            lastName,
                                            string            password,
                                            CancellationToken cancellationToken = default
    ) {
        var user = new User {
                                Email          = email,
                                UserName       = userName,
                                FirstName      = firstName,
                                LastName       = lastName,
                                EmailConfirmed = false,
                                CreatedAt      = DateTimeOffset.UtcNow,
                                CreatedBy      = Guid.Empty // System created
                            };

        var result = await userManager.CreateAsync(user, password);

        if (!result.Succeeded) {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"Kullanıcı oluşturulamadı: {errors}");
        }

        // Varsayılan olarak user rolü ata
        await userManager.AddToRoleAsync(user, "user");

        return user;
    }

    public async Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default) {
        return await userManager.Users.AnyAsync(u => u.Email == email, cancellationToken);
    }

    public async Task<bool> UserNameExistsAsync(string userName, CancellationToken cancellationToken = default) {
        return await userManager.Users.AnyAsync(u => u.UserName == userName, cancellationToken);
    }

    public async Task LogoutUserAsync(Guid userId, CancellationToken cancellationToken = default) {
        await jwtProvider.RevokeAllUserTokensAsync(userId, cancellationToken);
    }

    public async Task<IList<string>> GetUserRolesAsync(User user, CancellationToken cancellationToken = default) {
        return await userManager.GetRolesAsync(user);
    }

    public async Task<IList<string>> GetUserPoliciesAsync(User user, CancellationToken cancellationToken = default) {
        var userRoles = await userManager.GetRolesAsync(user);
        var policies  = new List<string>();

        foreach (var roleName in userRoles) {
            var role = await roleRepository.FirstOrDefaultAsync(
                                                                r => r.Name == roleName,
                                                                cancellationToken
                                                               );

            if (role?.Policies != null) {
                policies.AddRange(role.Policies.Select(p => p.Name));
            }
        }

        return policies.Distinct().ToList();
    }
}