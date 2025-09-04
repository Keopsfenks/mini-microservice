using System.Text.Json.Serialization;

namespace Catalog.Domain.Events;

public abstract record CatalogEvent {
    public Guid           Id            { get; init; } = Guid.NewGuid();
    public DateTimeOffset OccurredOn    { get; init; } = DateTimeOffset.UtcNow;
    public string         EventType     { get; init; } = string.Empty;
    public string         Source        { get; init; } = "CatalogApi";
    public string?        UserId        { get; init; }
    public string?        CorrelationId { get; init; }
}

public record ProductCreatedEvent : CatalogEvent {
    public ProductCreatedEvent() {
        EventType = "ProductCreated";
    }

    public Guid    ProductId    { get; init; }
    public string  ProductName  { get; init; } = string.Empty;
    public Guid?   CategoryId   { get; init; }
    public string? CategoryName { get; init; }
    public decimal BasePrice    { get; init; }
    public string? Brand        { get; init; }
    public string? Barcode      { get; init; }
}

public record ProductUpdatedEvent : CatalogEvent {
    public ProductUpdatedEvent() {
        EventType = "ProductUpdated";
    }

    public Guid                       ProductId    { get; init; }
    public string                     ProductName  { get; init; } = string.Empty;
    public Guid?                      CategoryId   { get; init; }
    public string?                    CategoryName { get; init; }
    public decimal                    BasePrice    { get; init; }
    public string?                    Brand        { get; init; }
    public string?                    Barcode      { get; init; }
    public Dictionary<string, object> Changes      { get; init; } = new();
}

public record ProductDeletedEvent : CatalogEvent {
    public ProductDeletedEvent() {
        EventType = "ProductDeleted";
    }

    public Guid    ProductId    { get; init; }
    public string  ProductName  { get; init; } = string.Empty;
    public Guid?   CategoryId   { get; init; }
    public string? CategoryName { get; init; }
}

public record CategoryCreatedEvent : CatalogEvent {
    public CategoryCreatedEvent() {
        EventType = "CategoryCreated";
    }

    public Guid    CategoryId   { get; init; }
    public string  CategoryName { get; init; } = string.Empty;
    public string? Description  { get; init; }
}

public record CategoryUpdatedEvent : CatalogEvent {
    public CategoryUpdatedEvent() {
        EventType = "CategoryUpdated";
    }

    public Guid                       CategoryId   { get; init; }
    public string                     CategoryName { get; init; } = string.Empty;
    public string?                    Description  { get; init; }
    public Dictionary<string, object> Changes      { get; init; } = new();
}

public record CategoryDeletedEvent : CatalogEvent {
    public CategoryDeletedEvent() {
        EventType = "CategoryDeleted";
    }

    public Guid   CategoryId   { get; init; }
    public string CategoryName { get; init; } = string.Empty;
}