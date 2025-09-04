using MassTransit;
using Microsoft.Extensions.Logging;
using Shared.Contracts.Events;
using Catalog.Infrastructure.Services;
using Shared.Contracts.Commands;

namespace Catalog.Infrastructure.Consumers;

/// <summary>
/// Consumer for UserRegisteredEvent to create user-specific database
/// </summary>
public class UserRegisteredEventConsumer : IConsumer<UserRegisteredEvent> {
    private readonly ILogger<UserRegisteredEventConsumer> _logger;
    private readonly IUserDatabaseService                 _userDatabaseService;
    private readonly IPublishEndpoint                     _publishEndpoint;

    public UserRegisteredEventConsumer(ILogger<UserRegisteredEventConsumer> logger,
                                       IUserDatabaseService                 userDatabaseService,
                                       IPublishEndpoint                     publishEndpoint
    ) {
        _logger              = logger;
        _userDatabaseService = userDatabaseService;
        _publishEndpoint     = publishEndpoint;
    }

    public async Task Consume(ConsumeContext<UserRegisteredEvent> context) {
        var message = context.Message;

        _logger.LogInformation("Processing UserRegisteredEvent for user {UserId} - {Email}",
                               message.UserId, message.Email);

        try {
            // Create user-specific database
            var (success, connectionString, errorMessage)
                = await _userDatabaseService.CreateUserDatabaseAsync(message.UserId);

            if (!success) {
                _logger.LogError("Failed to create database for user {UserId}: {ErrorMessage}",
                                 message.UserId, errorMessage);

                // Publish failure event
                await _publishEndpoint.Publish(new UserDatabaseCreationFailedEvent {
                                                   UserId        = message.UserId,
                                                   Email         = message.Email,
                                                   UserName      = message.UserName,
                                                   ErrorMessage  = errorMessage,
                                                   FailureReason = "Database creation failed",
                                                   FailedAt      = DateTime.UtcNow
                                               });
                return;
            }

            // Seed the database with initial data
            var seedSuccess = await _userDatabaseService.SeedUserDatabaseAsync(connectionString, message.UserId);

            if (!seedSuccess) {
                _logger.LogError("Failed to seed database for user {UserId}", message.UserId);

                // Publish failure event
                await _publishEndpoint.Publish(new UserDatabaseCreationFailedEvent {
                                                   UserId        = message.UserId,
                                                   Email         = message.Email,
                                                   UserName      = message.UserName,
                                                   ErrorMessage  = "Database seeding failed",
                                                   FailureReason = "Seed data insertion failed",
                                                   FailedAt      = DateTime.UtcNow
                                               });
                await _publishEndpoint.Publish(new DeleteUserCommand() {
                                                                           UserId   = message.UserId,
                                                                           Email    = message.Email,
                                                                           UserName = message.UserName,
                                                                           Reason
                                                                               = "Rolling back due to database seeding failure",
                                                                           RequestedAt = DateTime.UtcNow
                                                                       });
                return;
            }

            // Publish success event
            await _publishEndpoint.Publish(new UserDatabaseCreatedEvent {
                                                                            UserId = message.UserId,
                                                                            DatabaseName
                                                                                = $"UserCatalog_{message.UserId:N}",
                                                                            ConnectionString = connectionString,
                                                                            SeedDataAdded    = seedSuccess,
                                                                            CreatedAt        = DateTime.UtcNow
                                                                        });

            _logger.LogInformation("Successfully created and seeded database for user {UserId}", message.UserId);
        }
        catch (Exception ex) {
            _logger.LogError(ex, "Unexpected error while processing UserRegisteredEvent for user {UserId}",
                             message.UserId);

            // Publish failure event
            await _publishEndpoint.Publish(new UserDatabaseCreationFailedEvent {
                                                                                   UserId       = message.UserId,
                                                                                   Email        = message.Email,
                                                                                   UserName     = message.UserName,
                                                                                   ErrorMessage = ex.Message,
                                                                                   FailureReason
                                                                                       = "Unexpected error during processing",
                                                                                   FailedAt = DateTime.UtcNow
                                                                               });
        }
    }
}