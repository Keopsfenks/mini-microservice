namespace Shared.Contracts.Events;

public record CatalogItemCreatedEvent : IntegrationEvent
{
    public Guid ItemId { get; init; }
    public string Name { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public Guid UserId { get; init; }
    public DateTime CreatedAt { get; init; }
}
