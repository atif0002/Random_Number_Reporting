
using System.Net.Http.Json;
using ReportService.Models;

namespace ReportService.Services;

/// <summary>
/// Handles HTTP communication with RandomNumberService
/// and retrieves random-number generation history.
/// </summary>
public class RandomNumberServiceClient
{
    private readonly HttpClient _httpClient;

    /// <summary>
    /// Receives the configured HTTP client through dependency injection.
    /// </summary>
    public RandomNumberServiceClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    /// <summary>
    /// Retrieves all generation-history records from RandomNumberService.
    /// </summary>
    public async Task<List<GenerationHistoryRecord>> GetHistoryAsync()
    {
        // Request the generation history from the other microservice.
        var history = await _httpClient.GetFromJsonAsync<
            List<GenerationHistoryRecord>>("api/random/history");

        // Return an empty list if the response contains no records.
        return history ?? new List<GenerationHistoryRecord>();
    }
}
