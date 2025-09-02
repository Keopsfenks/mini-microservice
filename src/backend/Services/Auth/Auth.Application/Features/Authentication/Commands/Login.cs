using Auth.Application.Dtos;
using Auth.Application.Repositories;
using Auth.Application.Services;
using Auth.Domain.Database;
using Auth.Domain.Entities;
using Catalog.Infrastructure.Options;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TS.Result;

namespace Auth.Application.Features.Authentication.Commands;

public sealed record LoginRequest(
    string Email,
    string Password,
    bool   RememberMe
) : IRequest<Result<LoginResponseDto>>;

internal sealed record LoginHandler : IRequestHandler<LoginRequest, Result<LoginResponseDto>> {
    private readonly UserManager<User>        _userManager;
    private readonly JwtOptions               _jwtOptions;
    private readonly SignInManager<User>      _signInManager;
    private readonly IJwtTokenService         _jwtTokenService;
    private readonly IUnitOfWork              _unitOfWork;
    private readonly IHttpContextAccessor     _httpContextAccessor;
    private readonly IAuthRepository<Session> _sessionRepository;
    private readonly ILogger<LoginHandler>    _logger;

    public LoginHandler(UserManager<User>        userManager,
                        SignInManager<User>      signInManager,
                        IJwtTokenService         jwtTokenService,
                        IUnitOfWork              unitOfWork,
                        ILogger<LoginHandler>    logger,
                        IHttpContextAccessor     httpContextAccessor,
                        IOptions<JwtOptions>     jwtOptions,
                        IAuthRepository<Session> sessionRepository
    ) {
        _userManager         = userManager;
        _signInManager       = signInManager;
        _jwtTokenService     = jwtTokenService;
        _unitOfWork          = unitOfWork;
        _logger              = logger;
        _httpContextAccessor = httpContextAccessor;
        _sessionRepository   = sessionRepository;
        _jwtOptions          = jwtOptions.Value;
    }

    public async Task<Result<LoginResponseDto>> Handle(LoginRequest request, CancellationToken cancellationToken) {
        _logger.LogInformation("Login attempt for user: {Email}", request.Email);

        if (_httpContextAccessor.HttpContext == null) {
            _logger.LogError("HTTP context is null");
            throw new InvalidOperationException("HTTP context is not available");
        }

        var ipAddress = _httpContextAccessor.HttpContext.Connection.RemoteIpAddress?.ToString();
        var userAgent = _httpContextAccessor.HttpContext.Request.Headers.UserAgent.ToString();

        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user == null) {
            _logger.LogWarning("Login failed: User not found for email: {Email}", request.Email);
            throw new UnauthorizedAccessException("Invalid email or password");
        }

        var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true);
        if (!result.Succeeded) {
            _logger.LogWarning("Login failed for user: {Email}. Reason: {Reason}", request.Email, result.ToString());

            if (result.IsLockedOut)
                throw new UnauthorizedAccessException("Account is locked out");
            if (result.IsNotAllowed)
                throw new UnauthorizedAccessException("Account is not allowed to sign in");

            throw new UnauthorizedAccessException("Invalid email or password");
        }

        // Generate tokens
        var accessToken  = await _jwtTokenService.GenerateAccessTokenAsync(user, cancellationToken);
        var refreshToken = _jwtTokenService.GenerateRefreshToken();
        var session = new Session {
                                      UserId         = user.Id,
                                      RefreshToken   = refreshToken,
                                      ExpiresAt      = DateTime.UtcNow.AddDays(_jwtOptions.RefreshTokenExpiryDays),
                                      IpAddress      = ipAddress,
                                      UserAgent      = userAgent,
                                      CreateUserId   = user.Id,
                                  };

        var resultAdd = await _sessionRepository.AddAsync(session, cancellationToken);

        if (resultAdd.State != EntityState.Added)
            throw new Exception("Failed to create user session");
        
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("User {Email} logged in successfully", request.Email);

        return new LoginResponseDto {
                                        AccessToken  = accessToken,
                                        RefreshToken = session.RefreshToken,
                                        ExpiresAt    = session.ExpiresAt,
                                        User = new UserDto() {
                                                                 Id        = user.Id,
                                                                 Email     = user.Email!,
                                                                 FirstName = user.FirstName,
                                                                 LastName  = user.LastName,
                                                                 UserName  = user.UserName!
                                                             }
                                    };
    }
}