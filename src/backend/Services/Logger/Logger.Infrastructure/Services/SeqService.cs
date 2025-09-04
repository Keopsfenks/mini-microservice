using Logger.Infrastructure.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Text.Json;
using Logger.Infrastructure.Services.Interfaces;

namespace Logger.Infrastructure.Services;

public class SeqService : ISeqService {
    private readonly HttpClient          _httpClient;
    private readonly ILogger<SeqService> _logger;
    private readonly SeqOptions          _options;

    public SeqService(HttpClient httpClient, ILogger<SeqService> logger, IOptions<SeqOptions> options) {
        _httpClient = httpClient;
        _logger     = logger;
        _options    = options.Value;
    }

    public async Task<bool> IsHealthyAsync() {
        try {
            var response = await _httpClient.GetAsync($"{_options.Url}/api/health");
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex) {
            _logger.LogError(ex, "Seq health check failed");
            return false;
        }
    }

    public async Task<bool> SendLogAsync(object logData) {
        try {
            var json    = JsonSerializer.Serialize(logData);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync($"{_options.Url}/api/events/raw", content);

            return response.IsSuccessStatusCode;
        }
        catch (Exception ex) {
            _logger.LogError(ex, "Failed to send log to Seq");
            return false;
        }
    }
}