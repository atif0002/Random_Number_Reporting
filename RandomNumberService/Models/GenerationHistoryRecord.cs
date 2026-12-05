
namespace RandomNumberService.Models;

/// <summary>
/// Represents one random-number generation event.
/// This record will eventually be stored in Azure Table Storage.
/// </summary>
public class GenerationHistoryRecord
{
    /// <summary>
    /// Gets or sets the unique identifier for this generation.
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
    /// Gets or sets the generated random numbers.
    /// </summary>
    public List<int> Numbers { get; set; } = new();

    /// <summary>
    /// Gets or sets the date and time of generation.
    /// </summary>
    public DateTime Timestamp { get; set; }
}
