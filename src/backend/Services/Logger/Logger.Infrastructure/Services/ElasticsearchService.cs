using Logger.Infrastructure.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Text.Json;
using Logger.Infrastructure.Services.Interfaces;

namespace Logger.Infrastructure.Services;

public class ElasticsearchService : IElasticsearchService {
    private readonly HttpClient                    _httpClient;
    private readonly ILogger<ElasticsearchService> _logger;
    private readonly ElasticsearchOptions          _options;

    public ElasticsearchService(HttpClient                     httpClient,
                                ILogger<ElasticsearchService>  logger,
                                IOptions<ElasticsearchOptions> options
    ) {
        _httpClient = httpClient;
        _logger     = logger;
        _options    = options.Value;
    }

    public async Task<bool> IsHealthyAsync() {
        try {
            var response = await _httpClient.GetAsync($"{_options.Url}/_cluster/health");
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex) {
            _logger.LogError(ex, "Elasticsearch health check failed");
            return false;
        }
    }

    public async Task<bool> IndexLogAsync(object logData) {
        try {
            var json    = JsonSerializer.Serialize(logData);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

            var indexName = string.Format(_options.IndexFormat, DateTime.UtcNow);
            var response  = await _httpClient.PostAsync($"{_options.Url}/{indexName}/_doc", content);

            return response.IsSuccessStatusCode;
        }
        catch (Exception ex) {
            _logger.LogError(ex, "Failed to index log to Elasticsearch");
            return false;
        }
    }

    public async Task<IEnumerable<object>> SearchLogsAsync(string query, int from = 0, int size = 10) {
        try {
            var searchQuery = new {
                                      query = new {
                                                      query_string = new {
                                                                             query = query
                                                                         }
                                                  },
                                      from = from,
                                      size = size
                                  };

            var json    = JsonSerializer.Serialize(searchQuery);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

            var indexName = string.Format(_options.IndexFormat, DateTime.UtcNow);
            var response  = await _httpClient.PostAsync($"{_options.Url}/{indexName}/_search", content);

            if (response.IsSuccessStatusCode) {
                var responseContent = await response.Content.ReadAsStringAsync();
                var searchResult    = JsonSerializer.Deserialize<JsonElement>(responseContent);

                if (searchResult.TryGetProperty("hits", out var hits) &&
                    hits.TryGetProperty("hits", out var hitsArray)) {
                    var results = new List<object>();
                    foreach (var hit in hitsArray.EnumerateArray()) {
                        if (hit.TryGetProperty("_source", out var source)) {
                            results.Add(JsonSerializer.Deserialize<object>(source.GetRawText()));
                        }
                    }

                    return results;
                }
            }

            return Enumerable.Empty<object>();
        }
        catch (Exception ex) {
            _logger.LogError(ex, "Failed to search logs in Elasticsearch");
            return Enumerable.Empty<object>();
        }
    }
}