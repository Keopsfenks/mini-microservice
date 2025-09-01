using Auth.Application.Dtos;
using Auth.Application.Services;
using Auth.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;
using TS.Result;

namespace Auth.Application.Features.Authentication;

public sealed record RegisterRequest(
    string Email,
    string UserName,
    string FirstName,
    string LastName,
    string Password,
    string ConfirmPassword
) : IRequest<Result<RegisterResponse>>;

public sealed record RegisterResponse {
    public string Message { get; set; } = default!;
    public UserDto User { get; set; } = default!;
}

internal sealed class RegisterHandler(
    IAuthService authService,
    UserManager<User> userManager
) : IRequestHandler<RegisterRequest, Result<RegisterResponse>> {
    public async Task<Result<RegisterResponse>> Handle(RegisterRequest request, CancellationToken cancellationToken) {
        if (request.Password != request.ConfirmPassword) {
            return Result<RegisterResponse>.Failure("Şifreler eşleşmiyor");
        }

        if (await authService.EmailExistsAsync(request.Email, cancellationToken)) {
            return Result<RegisterResponse>.Failure("Bu email adresi zaten kullanılıyor");
        }

        if (await authService.UserNameExistsAsync(request.UserName, cancellationToken)) {
            return Result<RegisterResponse>.Failure("Bu kullanıcı adı zaten kullanılıyor");
        }

        try {
            var user = await authService.CreateUserAsync(
                request.Email,
                request.UserName,
                request.FirstName,
                request.LastName,
                request.Password,
                cancellationToken
            );

            var roles = await userManager.GetRolesAsync(user);

            var response = new RegisterResponse {
                Message = "Kullanıcı başarıyla oluşturuldu. Email adresinizi onaylamanız gerekmektedir.",
                User = new UserDto {
                    Id = user.Id,
                    UserName = user.UserName!,
                    Email = user.Email!,
                    FullName = user.FullName,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Roles = roles.ToList(),
                    Policies = new List<string> { "get" } // user role default policy
                }
            };

            return response;
        }
        catch (InvalidOperationException ex) {
            return Result<RegisterResponse>.Failure(ex.Message);
        }
    }
}
