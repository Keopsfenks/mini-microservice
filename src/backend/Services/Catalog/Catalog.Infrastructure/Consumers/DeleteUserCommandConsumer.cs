using MassTransit;
using Microsoft.Extensions.Logging;
using Shared.Contracts.Commands;
using Catalog.Infrastructure.Services;

namespace Catalog.Infrastructure.Consumers;

/// <summary>
/// Consumer for DeleteUserCommand to delete user-specific database
/// </summary>
public class DeleteUserCommandConsumer : IConsumer<DeleteUserCommand> {
    private readonly ILogger<DeleteUserCommandConsumer> _logger;
    private readonly IUserDatabaseService               _userDatabaseService;

    public DeleteUserCommandConsumer(ILogger<DeleteUserCommandConsumer> logger,
                                     IUserDatabaseService               userDatabaseService
    ) {
        _logger              = logger;
        _userDatabaseService = userDatabaseService;
    }

    public async Task Consume(ConsumeContext<DeleteUserCommand> context) {
        var message = context.Message;

        _logger.LogWarning("Processing DeleteUserCommand for user {UserId} - {Email}. Reason: {Reason}",
                           message.UserId, message.Email, message.Reason);

        try {
            // Delete user-specific database
            var success = await _userDatabaseService.DeleteUserDatabaseAsync(message.UserId);

            if (success) {
                _logger.LogInformation("Successfully deleted database for user {UserId} - {Email} as compensating action. Reason: {Reason}",
                                       message.UserId, message.Email, message.Reason);
            }
            else {
                _logger.LogError("Failed to delete database for user {UserId} - {Email}", message.UserId,
                                 message.Email);
            }
        }
        catch (Exception ex) {
            _logger.LogError(ex, "Unexpected error while processing DeleteUserCommand for user {UserId}",
                             message.UserId);
        }
    }
}