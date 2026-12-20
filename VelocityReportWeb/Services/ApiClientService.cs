using System.Text.Json;

namespace VelocityReportWeb.Services;

public class ApiClientService
{
    private readonly HttpClient _http;
    private readonly ILogger<ApiClientService> _logger;

    // JsonSerializerDefaults.Web = case-insensitive names (so "voucherNo" fills VoucherNo)
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public ApiClientService(HttpClient http, ILogger<ApiClientService> logger)
    {
        _http = http;
        _logger = logger;
    }

    public async Task<ApiResponse<T>> GetAsync<T>(string endpoint)
    {
        try
        {
            var response = await _http.GetAsync(endpoint);
            var json = await response.Content.ReadAsStringAsync();

            var parsed = JsonSerializer.Deserialize<ApiResponse<T>>(json, JsonOptions);
            return parsed ?? ApiResponse<T>.FailureResponse("Empty response from server.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "GET {Endpoint} failed", endpoint);
            return ApiResponse<T>.FailureResponse("Could not reach the API. Is VelocityReport.Api running?");
        }
    }
}
