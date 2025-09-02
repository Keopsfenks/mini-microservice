using MassTransit;

namespace Shared.Contracts.Sagas;

public class UserOnboardingSagaState : SagaStateMachineInstance
{
    public Guid CorrelationId { get; set; }
    public string CurrentState { get; set; } = string.Empty;
    
    // User data
    public Guid UserId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    
    // Saga tracking
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public bool IsWelcomeEmailSent { get; set; }
    public bool IsProfileSetupCompleted { get; set; }
    
    // Compensation tracking
    public bool IsUserCreationCompensated { get; set; }
}
