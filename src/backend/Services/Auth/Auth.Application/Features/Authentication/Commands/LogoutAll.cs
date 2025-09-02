using Auth.Application.Services;
using Auth.Domain.Database;
using MediatR;
using Microsoft.Extensions.Logging;
using TS.Result;

namespace Auth.Application.Features.Authentication.Commands;

public sealed record LogoutAllRequest(
    Guid UserId
) : IRequest<Result<string>>;

internal sealed record LogoutAllHandler : IRequestHandler<LogoutAllRequest, Result<string>> {
    private readonly IJwtTokenService          _jwtTokenService;
    private readonly IUnitOfWork               _unitOfWork;
    private readonly ILogger<LogoutAllHandler> _logger;

    public LogoutAllHandler(IJwtTokenService          jwtTokenService,
                            IUnitOfWork               unitOfWork,
                            ILogger<LogoutAllHandler> logger
    ) {
        _jwtTokenService = jwtTokenService;
        _unitOfWork      = unitOfWork;
        _logger          = logger;
    }

    public async Task<Result<string>> Handle(LogoutAllRequest request, CancellationToken cancellationToken) {
        _logger.LogInformation("Logout all sessions for user: {UserId}", request.UserId);

        await _jwtTokenService.RevokeAllUserSessionsAsync(request.UserId, "Logout all sessions", cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("All sessions revoked for user: {UserId}", request.UserId);

        return "Başarıyla tüm oturumlardan çıkış yapıldı.";
    }
}