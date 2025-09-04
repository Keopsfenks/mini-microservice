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

public sealed class JwtTokenService : IJwtTokenService {
    private readonly JwtOptions               _jwtOptions;
    private readonly UserManager<User>        _userManager;
    private readonly RoleManager<Role>        _roleManager;
    private readonly IAuthRepository<Session> _sessionRepository;

    public JwtTokenService(IOptions<JwtOptions>     jwtOptions,
                           UserManager<User>        userManager,
                           RoleManager<Role>        roleManager,
                           IAuthRepository<Session> sessionRepository
    ) {
        _jwtOptions        = jwtOptions.Value;
        _userManager       = userManager;
        _roleManager       = roleManager;
        _sessionRepository = sessionRepository;
    }

    public async Task<string> GenerateAccessTokenAsync(User user, CancellationToken cancellationToken = default) {
        var claims = new List<Claim> {
                                         new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                                         new(ClaimTypes.GivenName, user.UserName!),
                                         new(ClaimTypes.Email, user.Email!),
                                         new(ClaimTypes.Name, user.FirstName),
                                         new(ClaimTypes.Surname, user.LastName),
                                     };
        // Kullanıcının rollerini al
        var userRoles = await _userManager.GetRolesAsync(user);
        foreach (var role in userRoles) {
            claims.Add(new Claim(ClaimTypes.Role, role));

            // Role'ün policy claim'lerini al
            var roleEntity = await _roleManager.FindByNameAsync(role);
            if (roleEntity != null) {
                var roleClaims = await _roleManager.GetClaimsAsync(roleEntity);
                claims.AddRange(roleClaims);
            }
        }

        var key         = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.SecretKey));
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

    public string GenerateRefreshToken() {
        var       randomNumber = new byte[64];
        using var rng          = RandomNumberGenerator.Create();
        rng.GetBytes(randomNumber);
        return Convert.ToBase64String(randomNumber);
    }

    public async Task<Session> CreateSessionAsync(Guid              userId,
                                                  string?           ipAddress         = null,
                                                  string?           userAgent         = null,
                                                  CancellationToken cancellationToken = default
    ) {
        var refreshToken = GenerateRefreshToken();
        var session = new Session {
                                      UserId       = userId,
                                      RefreshToken = refreshToken,
                                      ExpiresAt    = DateTime.UtcNow.AddDays(_jwtOptions.RefreshTokenExpiryDays),
                                      IpAddress    = ipAddress,
                                      UserAgent    = userAgent
                                  };

        await _sessionRepository.AddAsync(session, cancellationToken);
        return session;
    }

    public async Task<Session?> GetActiveSessionAsync(string            refreshToken,
                                                      CancellationToken cancellationToken = default
    ) {
        return await _sessionRepository.FirstOrDefaultAsync(
                                                            s => s.RefreshToken == refreshToken && s.IsActive,
                                                            cancellationToken
                                                           );
    }

    public async Task RevokeSessionAsync(string            refreshToken,
                                         string            reason            = "Manual revocation",
                                         CancellationToken cancellationToken = default
    ) {
        var session = await _sessionRepository.FirstOrDefaultAsync(
                                                                   s => s.RefreshToken == refreshToken,
                                                                   cancellationToken
                                                                  );

        if (session != null) {
            session.IsRevoked     = true;
            session.RevokedReason = reason;
            session.RevokedAt     = DateTime.UtcNow;
            _sessionRepository.Update(session);
        }
    }

    public async Task RevokeAllUserSessionsAsync(Guid              userId,
                                                 string            reason            = "Logout all sessions",
                                                 CancellationToken cancellationToken = default
    ) {
        var sessions = _sessionRepository.Where(s => s.UserId == userId && !s.IsRevoked);

        foreach (var session in sessions) {
            session.IsRevoked     = true;
            session.RevokedReason = reason;
            session.RevokedAt     = DateTime.UtcNow;
        }

        _sessionRepository.UpdateRange(sessions.ToList());
    }

    public ClaimsPrincipal? GetPrincipalFromExpiredToken(string token) {
        var tokenValidationParameters = new TokenValidationParameters {
                                                                          ValidateAudience         = false,
                                                                          ValidateIssuer           = false,
                                                                          ValidateIssuerSigningKey = true,
                                                                          IssuerSigningKey
                                                                              = new SymmetricSecurityKey(Encoding.UTF8
                                                                                  .GetBytes(_jwtOptions
                                                                                      .SecretKey)),
                                                                          ValidateLifetime
                                                                              = false // Token süresi dolmuş olabilir
                                                                      };

        var tokenHandler = new JwtSecurityTokenHandler();
        var principal    = tokenHandler.ValidateToken(token, tokenValidationParameters, out var securityToken);

        if (securityToken is not JwtSecurityToken jwtSecurityToken ||
            !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256,
                                                StringComparison.InvariantCultureIgnoreCase)) {
            return null;
        }

        return principal;
    }

    public async Task<bool> ValidateRefreshTokenAsync(string            refreshToken,
                                                      CancellationToken cancellationToken = default
    ) {
        return !string.IsNullOrEmpty(refreshToken);
    }
}