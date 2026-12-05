
using RandomNumberService.Models;

namespace RandomNumberService.Services;

/// <summary>
/// Defines operations for saving and retrieving
/// random-number generation history.
/// </summary>
public interface IGenerationHistoryRepository
{
    /// <summary>
    /// Saves a completed generation record.
    /// </summary>
    void Add(GenerationHistoryRecord record);

    /// <summary>
    /// Retrieves all saved generation records.
    /// </summary>
    IReadOnlyList<GenerationHistoryRecord> GetAll();
}
