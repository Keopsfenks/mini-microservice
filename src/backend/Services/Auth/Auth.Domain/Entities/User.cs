using Microsoft.AspNetCore.Identity;

namespace Auth.Domain.Entities;

public sealed class User : IdentityUser<Guid>
{
    public User()
    {
        Id = Guid.CreateVersion7();
    }

    public string FirstName { get; set; } = default!;
    public string LastName  { get; set; } = default!;
    public string FullName  => $"{FirstName} {LastName}";

    #region Audit Log
    public DateTimeOffset  CreatedAt { get; set; }
    public Guid            CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public Guid?           UpdatedBy { get; set; }
    public bool            IsDeleted { get; set; }
    public DateTimeOffset? DeletedAt { get; set; }
    public Guid?           DeletedBy { get; set; }
    #endregion

    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    public ICollection<Session>  Sessions  { get; set; } = new List<Session>();
}