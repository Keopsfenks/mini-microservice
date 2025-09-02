using Shared.Contracts.Events;
using Shared.Contracts.Sagas;
using MassTransit;

namespace Shared.Infrastructure.Sagas;

public class UserOnboardingSaga : MassTransitStateMachine<UserOnboardingSagaState> {
    public State UserRegistered        { get; private set; } = null!;
    public State WelcomeEmailSent      { get; private set; } = null!;
    public State ProfileSetupCompleted { get; private set; } = null!;
    public State Completed             { get; private set; } = null!;
    public State Failed                { get; private set; } = null!;

    public Event<UserRegisteredEvent>     UserRegisteredEvent     { get; private set; } = null!;
    public Event<CatalogItemCreatedEvent> CatalogItemCreatedEvent { get; private set; } = null!;

    public UserOnboardingSaga() {
        InstanceState(x => x.CurrentState);

        Event(() => UserRegisteredEvent,     x => x.CorrelateById(context => context.Message.CorrelationId));
        Event(() => CatalogItemCreatedEvent, x => x.CorrelateById(context => context.Message.CorrelationId));

        Initially(
                  When(UserRegisteredEvent)
                      .Then(context => {
                                context.Saga.UserId        = context.Message.UserId;
                                context.Saga.Email         = context.Message.Email;
                                context.Saga.UserName      = context.Message.UserName;
                                context.Saga.CreatedAt     = DateTime.UtcNow;
                                context.Saga.CorrelationId = context.Message.CorrelationId;
                            })
                      .TransitionTo(UserRegistered)
                 );

        During(UserRegistered,
               When(CatalogItemCreatedEvent)
                   .Then(context => { context.Saga.IsProfileSetupCompleted = true; })
                   .TransitionTo(ProfileSetupCompleted)
              );

        During(ProfileSetupCompleted,
               When(CatalogItemCreatedEvent)
                   .Then(context => { context.Saga.CompletedAt = DateTime.UtcNow; })
                   .TransitionTo(Completed)
              );

        SetCompletedWhenFinalized();
    }
}