using Auth.Domain.Entities;

namespace Auth.Application.Services;

/// <summary>
/// JWT token oluşturma ve yönetimi için servis arayüzü.
/// </summary>
public interface IJwtProvider {
    Task<string> CreateTokenAsync(User user, string password, CancellationToken cancellationToken = default);
    Task<string> CreateRefreshTokenAsync(User user, CancellationToken cancellationToken = default);
    Task<bool> ValidateRefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default);
    Task<User?> GetUserFromRefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default);
    Task RevokeRefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default);
    Task RevokeAllUserTokensAsync(Guid userId, CancellationToken cancellationToken = default);
}
