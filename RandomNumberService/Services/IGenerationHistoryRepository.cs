
using RandomNumberService.Models;

namespace RandomNumberService.Services;

/// <summary>
/// Defines asynchronous operations for saving and retrieving
/// random-number generation history.
/// </summary>
public interface IGenerationHistoryRepository
{
    /// <summary>
    /// Asynchronously saves a completed generation record.
    /// </summary>
    Task AddAsync(GenerationHistoryRecord record);

    /// <summary>
    /// Asynchronously retrieves all saved generation records.
    /// </summary>
    Task<IReadOnlyList<GenerationHistoryRecord>> GetAllAsync();
}

