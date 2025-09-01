using Auth.Application.Dtos;
using Auth.Application.Services;
using Auth.Domain.Entities;
using MediatR;
using TS.Result;

namespace Auth.Application.Features.Authentication;

public sealed record RefreshTokenRequest(
    string RefreshToken
) : IRequest<Result<RefreshTokenResponse>>;

public sealed record RefreshTokenResponse {
    public string AccessToken { get; set; } = default!;
    public string RefreshToken { get; set; } = default!;
    public UserDto User { get; set; } = default!;
}

internal sealed class RefreshTokenHandler(
    IJwtProvider jwtProvider,
    IAuthService authService
) : IRequestHandler<RefreshTokenRequest, Result<RefreshTokenResponse>> {
    public async Task<Result<RefreshTokenResponse>> Handle(RefreshTokenRequest request, CancellationToken cancellationToken) {
        if (!await jwtProvider.ValidateRefreshTokenAsync(request.RefreshToken, cancellationToken)) {
            return Result<RefreshTokenResponse>.Failure("Geçersiz veya süresi dolmuş refresh token");
        }

        var user = await jwtProvider.GetUserFromRefreshTokenAsync(request.RefreshToken, cancellationToken);
        if (user is null) {
            return Result<RefreshTokenResponse>.Failure("Kullanıcı bulunamadı");
        }

        // Eski refresh token'ı iptal et
        await jwtProvider.RevokeRefreshTokenAsync(request.RefreshToken, cancellationToken);

        // Yeni tokenlar oluştur
        var newAccessToken = await jwtProvider.CreateTokenAsync(user, string.Empty, cancellationToken);
        var newRefreshToken = await jwtProvider.CreateRefreshTokenAsync(user, cancellationToken);
        var roles = await authService.GetUserRolesAsync(user, cancellationToken);
        var policies = await authService.GetUserPoliciesAsync(user, cancellationToken);

        var response = new RefreshTokenResponse {
            AccessToken = newAccessToken,
            RefreshToken = newRefreshToken,
            User = new UserDto {
                Id = user.Id,
                UserName = user.UserName!,
                Email = user.Email!,
                FullName = user.FullName,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Roles = roles.ToList(),
                Policies = policies.ToList()
            }
        };

        return response;
    }
}
