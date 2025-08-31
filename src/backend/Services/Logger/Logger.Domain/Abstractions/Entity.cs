namespace Logger.Domain.Abstractions;

/// <summary>
/// Represents a base entity with a unique identifier.
/// </summary>
public abstract class Entity {
    protected Entity() {
        Id = Guid.CreateVersion7();
    }

    public Guid Id { get; init; }

    #region Audit Log
    public DateTimeOffset  CreateAt       { get; set; }
    public DateTimeOffset? UpdateAt       { get; set; }
    public bool            IsDeleted      { get; set; }
    public DateTimeOffset? DeleteAt       { get; set; }

    #endregion
}