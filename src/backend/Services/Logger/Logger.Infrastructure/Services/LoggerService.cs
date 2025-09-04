using Logger.Domain.Enums;
using Logger.Infrastructure.Services.Interfaces;
using Microsoft.Extensions.Logging;
using LogLevel = Logger.Domain.Enums.LogLevel;

namespace Logger.Infrastructure.Services;

public class LoggerService : ILoggerService {
    private readonly ILogger<LoggerService> _logger;

    public LoggerService(ILogger<LoggerService> logger) {
        _logger = logger;
    }

    public async Task LogAsync(LogLevel                    level,
                               LogSource                   source,
                               string                      message,
                               Dictionary<string, object>? properties = null
    ) {
        var logMessage = $"[{source}] {message}";

        switch (level) {
            case LogLevel.Trace:
                _logger.LogTrace(logMessage);
            break;
            case LogLevel.Debug:
                _logger.LogDebug(logMessage);
            break;
            case LogLevel.Information:
                _logger.LogInformation(logMessage);
            break;
            case LogLevel.Warning:
                _logger.LogWarning(logMessage);
            break;
            case LogLevel.Error:
                _logger.LogError(logMessage);
            break;
            case LogLevel.Critical:
                _logger.LogCritical(logMessage);
            break;
        }

        await Task.CompletedTask;
    }

    public async Task LogErrorAsync(LogSource                   source,
                                    string                      message,
                                    Exception?                  exception  = null,
                                    Dictionary<string, object>? properties = null
    ) {
        var logMessage = $"[{source}] {message}";

        if (exception != null) {
            _logger.LogError(exception, logMessage);
        }
        else {
            _logger.LogError(logMessage);
        }

        await Task.CompletedTask;
    }

    public async Task LogWarningAsync(LogSource source, string message, Dictionary<string, object>? properties = null) {
        await LogAsync(LogLevel.Warning, source, message, properties);
    }

    public async Task LogInformationAsync(LogSource                   source,
                                          string                      message,
                                          Dictionary<string, object>? properties = null
    ) {
        await LogAsync(LogLevel.Information, source, message, properties);
    }
}