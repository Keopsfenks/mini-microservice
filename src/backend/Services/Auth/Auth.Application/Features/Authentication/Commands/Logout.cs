using Auth.Application.Services;
using Auth.Domain.Database;
using MediatR;
using Microsoft.Extensions.Logging;
using TS.Result;

namespace Auth.Application.Features.Authentication.Commands;

public sealed record LogoutRequest(
    string RefreshToken
) : IRequest<Result<string>>;

internal sealed record LogoutHandler : IRequestHandler<LogoutRequest, Result<string>> {
    private readonly IJwtTokenService       _jwtTokenService;
    private readonly IUnitOfWork            _unitOfWork;
    private readonly ILogger<LogoutHandler> _logger;

    public LogoutHandler(IJwtTokenService       jwtTokenService,
                         IUnitOfWork            unitOfWork,
                         ILogger<LogoutHandler> logger
    ) {
        _jwtTokenService = jwtTokenService;
        _unitOfWork      = unitOfWork;
        _logger          = logger;
    }

    public async Task<Result<string>> Handle(LogoutRequest request, CancellationToken cancellationToken) {
        _logger.LogInformation("Logout attempt");

        await _jwtTokenService.RevokeSessionAsync(request.RefreshToken, "User logout", cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("User logged out successfully");

        return "Başarıyla çıkış yapıldı.";
    }
}