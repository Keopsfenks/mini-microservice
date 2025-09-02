using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;

namespace Shared.Infrastructure.Messaging;

public interface IIdempotencyService
{
    Task<bool> IsProcessedAsync(string messageId, CancellationToken cancellationToken = default);
    Task MarkAsProcessedAsync(string messageId, TimeSpan? expiry = null, CancellationToken cancellationToken = default);
}

public class IdempotencyService : IIdempotencyService
{
    private readonly IDistributedCache _cache;
    private readonly ILogger<IdempotencyService> _logger;
    private const string KeyPrefix = "idempotency:";

    public IdempotencyService(IDistributedCache cache, ILogger<IdempotencyService> logger)
    {
        _cache = cache;
        _logger = logger;
    }

    public async Task<bool> IsProcessedAsync(string messageId, CancellationToken cancellationToken = default)
    {
        var key = $"{KeyPrefix}{messageId}";
        var result = await _cache.GetStringAsync(key, cancellationToken);
        return !string.IsNullOrEmpty(result);
    }

    public async Task MarkAsProcessedAsync(string messageId, TimeSpan? expiry = null, CancellationToken cancellationToken = default)
    {
        var key = $"{KeyPrefix}{messageId}";
        var options = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = expiry ?? TimeSpan.FromHours(24)
        };

        await _cache.SetStringAsync(key, DateTime.UtcNow.ToString(), options, cancellationToken);
        _logger.LogDebug("Marked message {MessageId} as processed", messageId);
    }
}
