
namespace ReportService.Models;

/// <summary>
/// Represents one random-number generation record
/// retrieved from RandomNumberService.
/// </summary>
public class GenerationHistoryRecord
{
    /// <summary>
    /// Gets or sets the unique identifier of this generation.
    /// </summary>
    public string GenerationId { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the minimum permitted random number.
    /// </summary>
    public int Minimum { get; set; }

    /// <summary>
    /// Gets or sets the maximum permitted random number.
    /// </summary>
    public int Maximum { get; set; }

    /// <summary>
    /// Gets or sets the number of random values generated.
    /// </summary>
    public int Quantity { get; set; }

    /// <summary>
    /// Gets or sets the collection of generated random numbers.
    /// </summary>
    public List<int> Numbers { get; set; } = new();

    /// <summary>
    /// Gets or sets the date and time of number generation.
    /// </summary>
    public DateTime Timestamp { get; set; }
}
