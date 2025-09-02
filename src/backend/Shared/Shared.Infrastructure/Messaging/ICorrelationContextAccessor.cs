namespace Shared.Infrastructure.Messaging;

public interface ICorrelationContextAccessor
{
    Guid CorrelationId { get; set; }
    Guid? UserId { get; set; }
    string? TraceId { get; set; }
}
