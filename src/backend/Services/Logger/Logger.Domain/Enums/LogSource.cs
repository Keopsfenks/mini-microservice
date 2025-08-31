namespace Logger.Domain.Enums;

/// <summary>
/// Represents the source of the log entry
/// </summary>
public enum LogSource {
    ApiGateway = 0,
    CatalogApi = 1,
    AuthApi    = 2,
    LoggerApi  = 3,
    External   = 4
}