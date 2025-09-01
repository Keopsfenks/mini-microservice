using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Auth.Application.Repositories;
using Auth.Application.Services;
using Auth.Domain.Entities;
using Auth.Infrastructure.Options;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Auth.Infrastructure.Services;

/// <summary>
/// JWT token oluşturma ve yönetimi servisi.
/// </summary>
internal sealed class JwtProvider(
    IOptions<JwtOptions> jwtOptions,
    UserManager<User> userManager,
    IAuthRepository<Session> sessionRepository,
    IAuthRepository<Role> roleRepository
) : IJwtProvider {
    private readonly JwtOptions _jwtOptions = jwtOptions.Value;

    public async Task<string> CreateTokenAsync(User user, string password, CancellationToken cancellationToken = default) {
        var roles = await userManager.GetRolesAsync(user);
        var policies = await GetUserPoliciesAsync(user, cancellationToken);

        var claims = new List<Claim> {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.UserName!),
            new(ClaimTypes.Email, user.Email!),
            new("FullName", user.FullName),
            new("FirstName", user.FirstName),
            new("LastName", user.LastName)
        };

        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));
        claims.AddRange(policies.Select(policy => new Claim("Policy", policy)));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.SecretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _jwtOptions.Issuer,
            audience: _jwtOptions.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_jwtOptions.AccessTokenExpiryMinutes),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public async Task<string> CreateRefreshTokenAsync(User user, CancellationToken cancellationToken = default) {
        var refreshToken = GenerateRefreshToken();
        
        var session = new Session {
            UserId = user.Id,
            RefreshToken = refreshToken,
            RefreshTokenExpiry = DateTimeOffset.UtcNow.AddDays(_jwtOptions.RefreshTokenExpiryDays),
            CreateAt = DateTimeOffset.UtcNow,
            IsActive = true
        };

        await sessionRepository.AddAsync(session, cancellationToken);
        return refreshToken;
    }

    public async Task<bool> ValidateRefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default) {
        var session = await sessionRepository.FirstOrDefaultAsync(
            s => s.RefreshToken == refreshToken && s.IsActive && s.RefreshTokenExpiry > DateTimeOffset.UtcNow,
            cancellationToken
        );

        return session is not null;
    }

    public async Task<User?> GetUserFromRefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default) {
        var session = await sessionRepository.FirstOrDefaultAsync(
            s => s.RefreshToken == refreshToken && s.IsActive && s.RefreshTokenExpiry > DateTimeOffset.UtcNow,
            cancellationToken
        );

        if (session is null) return null;

        return await userManager.FindByIdAsync(session.UserId.ToString());
    }

    public async Task RevokeRefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default) {
        var session = await sessionRepository.FirstOrDefaultAsync(
            s => s.RefreshToken == refreshToken,
            cancellationToken
        );

        if (session is not null) {
            session.IsActive = false;
            session.RevokedAt = DateTimeOffset.UtcNow;
            sessionRepository.Update(session);
        }
    }

    public async Task RevokeAllUserTokensAsync(Guid userId, CancellationToken cancellationToken = default) {
        var sessions = sessionRepository.Where(s => s.UserId == userId && s.IsActive);
        
        foreach (var session in sessions) {
            session.IsActive = false;
            session.RevokedAt = DateTimeOffset.UtcNow;
        }

        sessionRepository.UpdateRange(sessions.ToList());
    }

    private static string GenerateRefreshToken() {
        var randomBytes = new byte[64];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomBytes);
        return Convert.ToBase64String(randomBytes);
    }

    private async Task<List<string>> GetUserPoliciesAsync(User user, CancellationToken cancellationToken = default) {
        var userRoles = await userManager.GetRolesAsync(user);
        var policies = new List<string>();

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
