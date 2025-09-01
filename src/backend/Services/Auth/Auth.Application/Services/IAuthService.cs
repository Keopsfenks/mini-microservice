using Auth.Domain.Entities;

namespace Auth.Application.Services;

/// <summary>
/// Authentication işlemleri için servis arayüzü.
/// </summary>
public interface IAuthService {
    Task<User?> ValidateUserAsync(string userNameOrEmail, string password, CancellationToken cancellationToken = default);
    Task<User> CreateUserAsync(string email, string userName, string firstName, string lastName, string password, CancellationToken cancellationToken = default);
    Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default);
    Task<bool> UserNameExistsAsync(string userName, CancellationToken cancellationToken = default);
    Task LogoutUserAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IList<string>> GetUserRolesAsync(User user, CancellationToken cancellationToken = default);
    Task<IList<string>> GetUserPoliciesAsync(User user, CancellationToken cancellationToken = default);
}
