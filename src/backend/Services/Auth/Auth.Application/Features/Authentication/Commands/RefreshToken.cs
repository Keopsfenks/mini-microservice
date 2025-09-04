using Auth.Application.Dtos;
using Auth.Application.Services;
using Auth.Domain.Database;
using Auth.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using TS.Result;

namespace Auth.Application.Features.Authentication.Commands;

public sealed record RefreshTokenRequest(
    string RefreshToken
) : IRequest<Result<RefreshTokenResponseDto>>;

internal sealed record RefreshTokenHandler : IRequestHandler<RefreshTokenRequest, Result<RefreshTokenResponseDto>> {
    private readonly UserManager<User>            _userManager;
    private readonly IJwtTokenService             _jwtTokenService;
    private readonly IUnitOfWork                  _unitOfWork;
    private readonly IHttpContextAccessor         _httpContextAccessor;
    private readonly ILogger<RefreshTokenHandler> _logger;

    public RefreshTokenHandler(UserManager<User>            userManager,
                               IJwtTokenService             jwtTokenService,
                               IUnitOfWork                  unitOfWork,
                               ILogger<RefreshTokenHandler> logger,
                               IHttpContextAccessor         httpContextAccessor
    ) {
        _userManager         = userManager;
        _jwtTokenService     = jwtTokenService;
        _unitOfWork          = unitOfWork;
        _logger              = logger;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<Result<RefreshTokenResponseDto>> Handle(RefreshTokenRequest request,
                                                              CancellationToken   cancellationToken
    ) {
        _logger.LogInformation("Refresh token attempt");

        if (_httpContextAccessor.HttpContext == null) {
            _logger.LogError("HTTP context is null");
            throw new InvalidOperationException("HTTP context is not available");
        }

        var ipAddress = _httpContextAccessor.HttpContext.Connection.RemoteIpAddress?.ToString();
        var userAgent = _httpContextAccessor.HttpContext.Request.Headers.UserAgent.ToString();

        var session = await _jwtTokenService.GetActiveSessionAsync(request.RefreshToken, cancellationToken);
        if (session == null) {
            _logger.LogWarning("Refresh token failed: Invalid or expired token");
            throw new UnauthorizedAccessException("Invalid or expired refresh token");
        }

        if (session.ExpiresAt <= DateTime.UtcNow) {
            _logger.LogWarning("Refresh token failed: Token expired for session: {SessionId}", session.Id);
            throw new UnauthorizedAccessException("Refresh token has expired");
        }

        var user = await _userManager.FindByIdAsync(session.UserId.ToString());
        if (user == null) {
            _logger.LogWarning("Refresh token failed: User not found for session: {SessionId}", session.Id);
            throw new UnauthorizedAccessException("User not found");
        }

        // Revoke the old session
        await _jwtTokenService.RevokeSessionAsync(request.RefreshToken, "Token refreshed", cancellationToken);

        // Create new session
        var accessToken = await _jwtTokenService.GenerateAccessTokenAsync(user, cancellationToken);
        var newSession  = await _jwtTokenService.CreateSessionAsync(user.Id, ipAddress, userAgent, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Token refreshed successfully for user: {UserId}", user.Id);

        return new RefreshTokenResponseDto {
                                               AccessToken  = accessToken,
                                               RefreshToken = newSession.RefreshToken,
                                               ExpiresAt    = newSession.ExpiresAt
                                           };
    }
}