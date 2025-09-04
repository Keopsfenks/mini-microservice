using Auth.Application.Dtos;
using Auth.Application.Repositories;
using Auth.Application.Services;
using Auth.Domain.Database;
using Auth.Domain.Entities;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TS.Result;
using MassTransit;
using Shared.Contracts.Events;

namespace Auth.Application.Features.Authentication.Commands;

public sealed record RegisterRequest(
    string Email,
    string Password,
    string FirstName,
    string LastName,
    string UserName
) : IRequest<Result<UserDto>>;

file sealed class Validator : AbstractValidator<RegisterRequest> {
    public Validator() {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(50);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(50);
        RuleFor(x => x.UserName).NotEmpty().MaximumLength(50);

        RuleFor(x => x.Password).NotEmpty().WithMessage("Password is required")
            .MinimumLength(8).WithMessage("Password must be at least 8 characters long")
            .Matches("[A-Z]").WithMessage("Password must contain at least one uppercase letter")
            .Matches("[a-z]").WithMessage("Password must contain at least one lowercase letter")
            .Matches("[0-9]").WithMessage("Password must contain at least one number")
            .Matches("[^a-zA-Z0-9]").WithMessage("Password must contain at least one special character");
    }
}

internal sealed record RegisterHandler : IRequestHandler<RegisterRequest, Result<UserDto>> {
    private readonly UserManager<User>        _userManager;
    private readonly IUnitOfWork              _unitOfWork;
    private readonly ILogger<RegisterHandler> _logger;
    private readonly IPublishEndpoint         _publishEndpoint;

    public RegisterHandler(UserManager<User>        userManager,
                           IUnitOfWork              unitOfWork,
                           ILogger<RegisterHandler> logger,
                           IPublishEndpoint         publishEndpoint
    ) {
        _userManager     = userManager;
        _unitOfWork      = unitOfWork;
        _logger          = logger;
        _publishEndpoint = publishEndpoint;
    }

    public async Task<Result<UserDto>> Handle(RegisterRequest request, CancellationToken cancellationToken) {
        _logger.LogInformation("Registration attempt for user: {Email}", request.Email);

        var existingUser = await _userManager.FindByEmailAsync(request.Email);
        if (existingUser != null) {
            _logger.LogWarning("Registration failed: User already exists for email: {Email}", request.Email);
            throw new InvalidOperationException("User with this email already exists");
        }

        var existingUserName = await _userManager.FindByNameAsync(request.UserName);
        if (existingUserName != null) {
            _logger.LogWarning("Registration failed: Username already exists: {UserName}", request.UserName);
            throw new InvalidOperationException("Username already exists");
        }

        var user = new User {
                                Email          = request.Email,
                                UserName       = request.UserName,
                                FirstName      = request.FirstName,
                                LastName       = request.LastName,
                                CreateAt       = DateTime.UtcNow,
                                EmailConfirmed = true
                            };

        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded) {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            _logger.LogError("Registration failed for user: {Email}. Errors: {Errors}", request.Email, errors);
            throw new InvalidOperationException($"User creation failed: {errors}");
        }

        // Assign default role
        await _userManager.AddToRoleAsync(user, "user");

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("User {Email} registered successfully with ID: {UserId}", request.Email, user.Id);

        // Publish UserRegisteredEvent to trigger saga
        await _publishEndpoint.Publish(new UserRegisteredEvent {
                                                                   UserId       = user.Id,
                                                                   Email        = user.Email,
                                                                   UserName     = user.UserName,
                                                                   RegisteredAt = DateTime.UtcNow
                                                               }, cancellationToken);

        _logger.LogInformation("UserRegisteredEvent published for user {UserId}", user.Id);

        return new UserDto {
                               Id        = user.Id,
                               Email     = user.Email,
                               FirstName = user.FirstName,
                               LastName  = user.LastName,
                               UserName  = user.UserName
                           };
    }
}