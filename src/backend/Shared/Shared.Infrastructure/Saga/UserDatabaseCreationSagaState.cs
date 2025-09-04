using MassTransit;

namespace Shared.Infrastructure.Saga;

/// <summary>
/// State for user database creation saga
/// </summary>
public sealed class UserDatabaseCreationSagaState : SagaStateMachineInstance {
    public Guid   CorrelationId { get; set; }
    public string CurrentState  { get; set; } = "Initial";

    // User information
    public Guid     UserId       { get; set; }
    public string   Email        { get; set; } = string.Empty;
    public string   UserName     { get; set; } = string.Empty;
    public DateTime RegisteredAt { get; set; }

    // Database creation info
    public string DatabaseName     { get; set; } = string.Empty;
    public string ConnectionString { get; set; } = string.Empty;
    public bool   DatabaseCreated  { get; set; }
    public bool   SeedDataAdded    { get; set; }

    // Error handling
    public string? ErrorMessage  { get; set; }
    public string? FailureReason { get; set; }
    public int     RetryCount    { get; set; }

    // Timestamps
    public DateTime  CreatedAt   { get; set; }
    public DateTime? CompletedAt { get; set; }
    public DateTime? FailedAt    { get; set; }
}