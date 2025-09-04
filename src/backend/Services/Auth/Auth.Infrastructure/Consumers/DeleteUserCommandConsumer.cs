using MassTransit;
using Microsoft.Extensions.Logging;
using Shared.Contracts.Commands;
using Auth.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Auth.Domain.Database;

namespace Auth.Infrastructure.Consumers;

/// <summary>
/// Consumer for DeleteUserCommand to handle compensating action
/// </summary>
public class DeleteUserCommandConsumer : IConsumer<DeleteUserCommand> {
    private readonly ILogger<DeleteUserCommandConsumer> _logger;
    private readonly UserManager<User>                  _userManager;
    private readonly IUnitOfWork                        _unitOfWork;

    public DeleteUserCommandConsumer(ILogger<DeleteUserCommandConsumer> logger,
                                     UserManager<User>                  userManager,
                                     IUnitOfWork                        unitOfWork
    ) {
        _logger      = logger;
        _userManager = userManager;
        _unitOfWork  = unitOfWork;
    }

    public async Task Consume(ConsumeContext<DeleteUserCommand> context) {
        var message = context.Message;

        _logger.LogWarning("Processing DeleteUserCommand for user {UserId} - {Email}. Reason: {Reason}",
                           message.UserId, message.Email, message.Reason);

        try {
            // Find the user
            var user = await _userManager.FindByIdAsync(message.UserId.ToString());

            if (user == null) {
                _logger.LogWarning("User {UserId} not found for deletion", message.UserId);
                return;
            }

            // Delete the user (compensating action)
            var result = await _userManager.DeleteAsync(user);

            if (!result.Succeeded) {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                _logger.LogError("Failed to delete user {UserId}: {Errors}", message.UserId, errors);
                return;
            }

            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Successfully deleted user {UserId} - {Email} as compensating action. Reason: {Reason}",
                                   message.UserId, message.Email, message.Reason);
        }
        catch (Exception ex) {
            _logger.LogError(ex, "Unexpected error while processing DeleteUserCommand for user {UserId}",
                             message.UserId);
        }
    }
}