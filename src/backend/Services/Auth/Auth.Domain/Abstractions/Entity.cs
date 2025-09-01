namespace Auth.Domain.Abstractions;

public abstract class Entity {
    public Entity() {
        Id = Guid.CreateVersion7();
    }

    public Guid Id { get; set; }

    #region Audit Log

    public bool            IsActive       { get; set; } = true;
    public DateTimeOffset  CreateAt       { get; set; }
    public Guid            CreateUserId   { get; set; } = default!;
    public string          CreateUserName { get; set; }
    public DateTimeOffset? UpdateAt       { get; set; }
    public Guid?           UpdateUserId   { get; set; }
    public string?         UpdateUserName { get; set; }
    public bool            IsDeleted      { get; set; }
    public DateTimeOffset? DeleteAt       { get; set; }
    public Guid?           DeleteUserId   { get; set; }

    #endregion
}