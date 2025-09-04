using MassTransit;
using Microsoft.Extensions.Logging;
using Shared.Contracts.Commands;
using Shared.Contracts.Events;

namespace Shared.Infrastructure.Saga;

/// <summary>
/// Saga for managing user database creation workflow
/// </summary>
public sealed class UserDatabaseCreationSaga : MassTransitStateMachine<UserDatabaseCreationSagaState> {
    private readonly ILogger<UserDatabaseCreationSaga> _logger;

    public UserDatabaseCreationSaga(ILogger<UserDatabaseCreationSaga> logger) {
        _logger = logger;
        InstanceState(x => x.CurrentState);

        Event(() => UserRegistered,             x => x.CorrelateById(m => m.Message.UserId));
        Event(() => UserDatabaseCreated,        x => x.CorrelateById(m => m.Message.UserId));
        Event(() => UserDatabaseCreationFailed, x => x.CorrelateById(m => m.Message.UserId));

        Initially(
                  When(UserRegistered)
                      .Then(context => {
                                context.Saga.UserId       = context.Message.UserId;
                                context.Saga.Email        = context.Message.Email;
                                context.Saga.UserName     = context.Message.UserName;
                                context.Saga.RegisteredAt = context.Message.RegisteredAt;
                                context.Saga.CreatedAt    = DateTime.UtcNow;
                                context.Saga.DatabaseName = $"UserCatalog_{context.Message.UserId:N}";

                                _logger.LogInformation("Starting user database creation saga for user {UserId}",
                                                       context.Message.UserId);
                            })
                      .TransitionTo(WaitingForDatabaseCreation)
                 );

        During(WaitingForDatabaseCreation,
               When(UserDatabaseCreated)
                   .Then(context => {
                             context.Saga.DatabaseCreated  = true;
                             context.Saga.SeedDataAdded    = context.Message.SeedDataAdded;
                             context.Saga.ConnectionString = context.Message.ConnectionString;
                             context.Saga.CompletedAt      = DateTime.UtcNow;

                             _logger.LogInformation("User database creation completed successfully for user {UserId}",
                                                    context.Message.UserId);
                         })
                   .TransitionTo(Completed)
                   .Finalize(),
               When(UserDatabaseCreationFailed)
                   .Then(context => {
                             context.Saga.ErrorMessage  = context.Message.ErrorMessage;
                             context.Saga.FailureReason = context.Message.FailureReason;
                             context.Saga.FailedAt      = DateTime.UtcNow;
                             context.Saga.RetryCount++;

                             _logger.LogError("User database creation failed for user {UserId}: {ErrorMessage}",
                                              context.Message.UserId, context.Message.ErrorMessage);
                         })
                   .Then(context => {
                             if (context.Saga.RetryCount < 3) {
                                 _logger
                                     .LogInformation("Retrying user database creation for user {UserId}, attempt {RetryCount}",
                                                     context.Saga.UserId, context.Saga.RetryCount);
                             }
                             else {
                                 _logger
                                     .LogError("Max retries exceeded for user {UserId}, initiating compensating action",
                                               context.Saga.UserId);
                             }
                         })
                   .If(context => context.Saga.RetryCount < 3, binder => {
                                                                   binder.TransitionTo(WaitingForDatabaseCreation);

                                                                   binder.Publish(context => new DeleteUserCommand {
                                                                       UserId
                                                                           = context.Saga.UserId,
                                                                       Email = context.Saga.Email,
                                                                       UserName
                                                                           = context.Saga.UserName,
                                                                       Reason
                                                                           = $"Database creation failed after attempts:",
                                                                       RequestedAt = DateTime
                                                                           .UtcNow
                                                                   });
                                                                   return binder;
                                                               })
              );

        During(CompensatingAction,
               Ignore(UserDatabaseCreated),
               Ignore(UserDatabaseCreationFailed)
              );

        SetCompletedWhenFinalized();
    }

    public State WaitingForDatabaseCreation { get; private set; } = null!;
    public State Completed                  { get; private set; } = null!;
    public State CompensatingAction         { get; private set; } = null!;

    public Event<UserRegisteredEvent>             UserRegistered             { get; private set; } = null!;
    public Event<UserDatabaseCreatedEvent>        UserDatabaseCreated        { get; private set; } = null!;
    public Event<UserDatabaseCreationFailedEvent> UserDatabaseCreationFailed { get; private set; } = null!;
}