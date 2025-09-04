namespace Shared.Contracts.Events;

/// <summary>
/// Event published when user-specific database is successfully created and seeded
/// </summary>
public sealed class UserDatabaseCreatedEvent : IntegrationEvent {
    public Guid     UserId           { get; set; }
    public string   DatabaseName     { get; set; } = string.Empty;
    public string   ConnectionString { get; set; } = string.Empty;
    public bool     SeedDataAdded    { get; set; }
    public DateTime CreatedAt        { get; set; }
}