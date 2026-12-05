using RandomNumberService.Models;

namespace RandomNumberService.Services;

/// <summary>
/// Temporarily stores generation history in application memory.
/// This implementation will later be replaced by Azure Table Storage.
/// </summary>
public class InMemoryGenerationHistoryRepository
    : IGenerationHistoryRepository
{
    // Holds generation records while the application is running.
    private readonly List<GenerationHistoryRecord> _records = new();

    /// <summary>
    /// Asynchronously adds a completed generation record to history.
    /// </summary>
    public Task AddAsync(GenerationHistoryRecord record)
    {
        _records.Add(record);

        return Task.CompletedTask;
    }

    /// <summary>
    /// Asynchronously returns all generation records, newest first.
    /// </summary>
    public Task<IReadOnlyList<GenerationHistoryRecord>> GetAllAsync()
    {
        IReadOnlyList<GenerationHistoryRecord> history = _records
            .OrderByDescending(record => record.Timestamp)
            .ToList();

        return Task.FromResult(history);
    }
}