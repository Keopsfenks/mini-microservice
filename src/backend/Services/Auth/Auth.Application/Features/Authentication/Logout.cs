using Auth.Application.Services;
using MediatR;
using TS.Result;

namespace Auth.Application.Features.Authentication;

public sealed record LogoutRequest(
    Guid UserId,
    string? RefreshToken = null
) : IRequest<Result<LogoutResponse>>;

public sealed record LogoutResponse {
    public string Message { get; set; } = default!;
}

internal sealed class LogoutHandler(
    IAuthService authService,
    IJwtProvider jwtProvider
) : IRequestHandler<LogoutRequest, Result<LogoutResponse>> {
    public async Task<Result<LogoutResponse>> Handle(LogoutRequest request, CancellationToken cancellationToken) {
        try {
            if (!string.IsNullOrEmpty(request.RefreshToken)) {
                await jwtProvider.RevokeRefreshTokenAsync(request.RefreshToken, cancellationToken);
            }

            await authService.LogoutUserAsync(request.UserId, cancellationToken);

            var response = new LogoutResponse {
                Message = "Başarıyla çıkış yapıldı"
            };

            return response;
        }
        catch (Exception ex) {
            return Result<LogoutResponse>.Failure($"Çıkış yapılırken hata oluştu: {ex.Message}");
        }
    }
}
