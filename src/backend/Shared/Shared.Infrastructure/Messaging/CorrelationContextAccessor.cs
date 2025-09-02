namespace Shared.Infrastructure.Messaging;

public class CorrelationContextAccessor : ICorrelationContextAccessor
{
    private static readonly AsyncLocal<CorrelationContext> _correlationContext = new();

    public Guid CorrelationId
    {
        get => _correlationContext.Value?.CorrelationId ?? Guid.NewGuid();
        set => EnsureContext().CorrelationId = value;
    }

    public Guid? UserId
    {
        get => _correlationContext.Value?.UserId;
        set => EnsureContext().UserId = value;
    }

    public string? TraceId
    {
        get => _correlationContext.Value?.TraceId;
        set => EnsureContext().TraceId = value;
    }

    private CorrelationContext EnsureContext()
    {
        return _correlationContext.Value ??= new CorrelationContext();
    }

    private class CorrelationContext
    {
        public Guid CorrelationId { get; set; } = Guid.NewGuid();
        public Guid? UserId { get; set; }
        public string? TraceId { get; set; }
    }
}
