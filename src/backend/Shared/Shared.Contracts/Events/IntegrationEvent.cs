namespace Shared.Contracts.Events;

/// <summary>
/// Base class for all integration events
/// </summary>
public abstract class IntegrationEvent {
    public Guid     Id        { get; } = Guid.NewGuid();
    public DateTime CreatedAt { get; } = DateTime.UtcNow;
    public string   EventType { get; } = string.Empty;

    protected IntegrationEvent() {
        EventType = GetType().Name;
    }
}