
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
    /// Adds a completed generation record to the history.
    /// </summary>
    public void Add(GenerationHistoryRecord record)
    {
        _records.Add(record);
    }

    /// <summary>
    /// Returns all generation records, newest first.
    /// </summary>
    public IReadOnlyList<GenerationHistoryRecord> GetAll()
    {
        return _records
            .OrderByDescending(record => record.Timestamp)
            .ToList();
    }
}
