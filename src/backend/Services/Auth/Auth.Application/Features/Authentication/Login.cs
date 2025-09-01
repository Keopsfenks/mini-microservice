using Auth.Application.Dtos;
using Auth.Application.Services;
using Auth.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TS.Result;

namespace Auth.Application.Features.Authentication;

public sealed record LoginRequest(
    string UserNameOrEmail,
    string Password
) : IRequest<Result<LoginResponse>>;

public sealed record LoginResponse {
    public string  AccessToken  { get; set; } = default!;
    public string  RefreshToken { get; set; } = default!;
    public UserDto User         { get; set; } = default!;
}

internal sealed class LoginHandler(
    UserManager<User>   userManager,
    SignInManager<User> signInManager,
    IJwtProvider        jwtProvider,
    IAuthService        authService
) : IRequestHandler<LoginRequest, Result<LoginResponse>> {
    public async Task<Result<LoginResponse>> Handle(LoginRequest request, CancellationToken cancellationToken) {
        User? user = await userManager.Users
                         .FirstOrDefaultAsync(p => p.Email == request.UserNameOrEmail || p.UserName == request.UserNameOrEmail,
                                              cancellationToken);

        if (user is null) {
            return Result<LoginResponse>.Failure("Kullanıcı bulunamadı");
        }

        SignInResult signInResult = await signInManager.CheckPasswordSignInAsync(user, request.Password, true);

        if (signInResult.IsLockedOut) {
            TimeSpan? timeSpan = user.LockoutEnd - DateTime.UtcNow;
            if (timeSpan is not null)
                return (500,
                        $"Şifrenizi 5 defa yanlış girdiğiniz için kullanıcı {Math.Ceiling(timeSpan.Value.TotalMinutes)} dakika süreyle bloke edilmiştir");
            else
                return (500, "Kullanıcınız 5 kez yanlış şifre girdiği için 5 dakika süreyle bloke edilmiştir");
        }

        if (signInResult.IsNotAllowed) {
            return (500, "Mail adresiniz onaylı değil");
        }

        if (!signInResult.Succeeded) {
            return (500, "Şifreniz yanlış");
        }

        var accessToken  = await jwtProvider.CreateTokenAsync(user, request.Password, cancellationToken);
        var refreshToken = await jwtProvider.CreateRefreshTokenAsync(user, cancellationToken);
        var roles        = await authService.GetUserRolesAsync(user, cancellationToken);
        var policies     = await authService.GetUserPoliciesAsync(user, cancellationToken);

        var response = new LoginResponse {
                                             AccessToken  = accessToken,
                                             RefreshToken = refreshToken,
                                             User = new UserDto {
                                                                    Id        = user.Id,
                                                                    UserName  = user.UserName!,
                                                                    Email     = user.Email!,
                                                                    FullName  = user.FullName,
                                                                    FirstName = user.FirstName,
                                                                    LastName  = user.LastName,
                                                                    Roles     = roles.ToList(),
                                                                    Policies  = policies.ToList()
                                                                }
                                         };

        return response;
    }
}