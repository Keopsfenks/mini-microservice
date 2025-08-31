namespace Catalog.Domain.Abstractions;


// <summary>
// Represents a base entity with a unique identifier.
// </summary>
public abstract class Entity {
    protected Entity() {
        Id = Guid.CreateVersion7();
    }
    
    public Guid Id { get; init; }
    
    #region Audit Log
    public bool            IsActive       { get; set; } = true;
    public DateTimeOffset  CreateAt       { get; set; }
    public Guid            CreateUserId   { get; set; } = default!;
    public string          CreateUserName { get; set; } = default!;
    public DateTimeOffset? UpdateAt       { get; set; }
    public Guid?           UpdateUserId   { get; set; }
    public string?         UpdateUserName { get; set; }
    public bool            IsDeleted      { get; set; }
    public DateTimeOffset? DeleteAt       { get; set; }
    public Guid?           DeleteUserId   { get; set; }

    #endregion
}