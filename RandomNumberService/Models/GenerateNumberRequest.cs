
namespace RandomNumberService.Models;

/// <summary>
/// Defines the data received by the Random Number API
/// when a client requests random number generation.
/// </summary>
public class GenerateNumbersRequest
{
    /// <summary>
    /// Gets or sets the lowest permitted random number.
    /// </summary>
    public int Minimum { get; set; }

    /// <summary>
    /// Gets or sets the highest permitted random number.
    /// </summary>
    public int Maximum { get; set; }

    /// <summary>
    /// Gets or sets the number of random values to generate.
    /// </summary>
    public int Quantity { get; set; }
}

