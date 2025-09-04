namespace Shared.Contracts.Events;

/// <summary>
/// Event published when a user is successfully registered
/// </summary>
public sealed class UserRegisteredEvent : IntegrationEvent {
    public Guid     UserId       { get; set; }
    public string   Email        { get; set; } = string.Empty;
    public string   UserName     { get; set; } = string.Empty;
    public DateTime RegisteredAt { get; set; }
}