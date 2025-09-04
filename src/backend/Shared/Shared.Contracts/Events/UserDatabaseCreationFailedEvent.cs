namespace Shared.Contracts.Events;

/// <summary>
/// Event published when user-specific database creation fails
/// </summary>
public sealed class UserDatabaseCreationFailedEvent : IntegrationEvent {
    public Guid     UserId        { get; set; }
    public string   Email         { get; set; } = string.Empty;
    public string   UserName      { get; set; } = string.Empty;
    public string   ErrorMessage  { get; set; } = string.Empty;
    public string   FailureReason { get; set; } = string.Empty;
    public DateTime FailedAt      { get; set; }
}