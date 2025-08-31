using Logger.Domain.Enums;

namespace Logger.Infrastructure.Services.Interfaces;

public interface ILoggerService {
    Task LogAsync(LogLevel level, LogSource source, string message, Dictionary<string, object>? properties = null);

    Task LogErrorAsync(LogSource                   source,
                       string                      message,
                       Exception?                  exception  = null,
                       Dictionary<string, object>? properties = null
    );

    Task LogWarningAsync(LogSource     source, string message, Dictionary<string, object>? properties = null);
    Task LogInformationAsync(LogSource source, string message, Dictionary<string, object>? properties = null);
}