using Shared.Contracts.Events;

namespace Shared.Contracts.Commands;

/// <summary>
/// Command to delete a user (compensating action)
/// </summary>
public class DeleteUserCommand : IntegrationEvent {
    public Guid     UserId      { get; set; }
    public string   Email       { get; set; } = string.Empty;
    public string   UserName    { get; set; } = string.Empty;
    public string   Reason      { get; set; } = string.Empty;
    public DateTime RequestedAt { get; set; }
}