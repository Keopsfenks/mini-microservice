using System.Security.Claims;
using Auth.Domain.Entities;

namespace Auth.Application.Services;

public interface IJwtTokenService {
    Task<string>     GenerateAccessTokenAsync(User user, CancellationToken cancellationToken = default);
    string           GenerateRefreshToken();
    ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
    Task<bool>       ValidateRefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default);
    Task<Session>    CreateSessionAsync(Guid userId, string? ipAddress = null, string? userAgent = null, CancellationToken cancellationToken = default);
    Task<Session?>   GetActiveSessionAsync(string refreshToken, CancellationToken cancellationToken = default);
    Task             RevokeSessionAsync(string refreshToken, string reason = "Manual revocation", CancellationToken cancellationToken = default);
    Task             RevokeAllUserSessionsAsync(Guid userId, string reason = "Logout all sessions", CancellationToken cancellationToken = default);
}