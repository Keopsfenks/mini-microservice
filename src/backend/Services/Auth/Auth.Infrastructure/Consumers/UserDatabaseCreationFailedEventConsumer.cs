using MassTransit;
using Microsoft.Extensions.Logging;
using Shared.Contracts.Events;
using Shared.Contracts.Commands;
using Auth.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Auth.Domain.Database;

namespace Auth.Infrastructure.Consumers;

/// <summary>
/// Consumer for UserDatabaseCreationFailedEvent to delete user as compensating action
/// </summary>
public class UserDatabaseCreationFailedEventConsumer : IConsumer<UserDatabaseCreationFailedEvent> {
    private readonly ILogger<UserDatabaseCreationFailedEventConsumer> _logger;
    private readonly UserManager<User>                                _userManager;
    private readonly IUnitOfWork                                      _unitOfWork;

    public UserDatabaseCreationFailedEventConsumer(ILogger<UserDatabaseCreationFailedEventConsumer> logger,
                                                   UserManager<User>                                userManager,
                                                   IUnitOfWork                                      unitOfWork
    ) {
        _logger      = logger;
        _userManager = userManager;
        _unitOfWork  = unitOfWork;
    }

    public async Task Consume(ConsumeContext<UserDatabaseCreationFailedEvent> context) {
        var message = context.Message;

        _logger.LogWarning("Processing UserDatabaseCreationFailedEvent for user {UserId} - {Email}. Reason: {FailureReason}",
                           message.UserId, message.Email, message.FailureReason);

        try {
            // Find the user
            var user = await _userManager.FindByIdAsync(message.UserId.ToString());

            if (user == null) {
                _logger.LogWarning("User {UserId} not found for deletion after database creation failure",
                                   message.UserId);
                return;
            }

            // Delete the user as compensating action
            var result = await _userManager.DeleteAsync(user);

            if (!result.Succeeded) {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                _logger.LogError("Failed to delete user {UserId} after database creation failure: {Errors}",
                                 message.UserId, errors);
                return;
            }

            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Successfully deleted user {UserId} - {Email} as compensating action after database creation failure. Reason: {FailureReason}",
                                   message.UserId, message.Email, message.FailureReason);
        }
        catch (Exception ex) {
            _logger.LogError(ex, "Unexpected error while processing UserDatabaseCreationFailedEvent for user {UserId}",
                             message.UserId);
        }
    }
}