using Microsoft.AspNetCore.Identity;

namespace Auth.Domain.Entities;

// <summary>
// Represents a user in the application.
// </summary>
public sealed class User : IdentityUser<Guid> {
    public User() {
        Id = Guid.CreateVersion7();
    }
    
    public string FirstName { get; set; } = default!;
    public string LastName  { get; set; } = default!;
    public string FullName  => $"{FirstName} {LastName}";

    public ICollection<Session> Sessions { get; set; } = new List<Session>();
    #region Audit Log
    public DateTimeOffset  CreateAt     { get; set; }
    public DateTimeOffset? UpdateAt     { get; set; }
    public bool            IsDeleted    { get; set; }
    public DateTimeOffset? DeleteAt     { get; set; }
    #endregion
}