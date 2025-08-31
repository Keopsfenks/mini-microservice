namespace Logger.Infrastructure.Services.Interfaces;

public interface IElasticsearchService {
    Task<bool>                IsHealthyAsync();
    Task<bool>                IndexLogAsync(object   logData);
    Task<IEnumerable<object>> SearchLogsAsync(string query, int from = 0, int size = 10);
}