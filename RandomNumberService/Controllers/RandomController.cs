
using Microsoft.AspNetCore.Mvc;
using RandomNumberService.Models;
using RandomNumberService.Services;

namespace RandomNumberService.Controllers;

/// <summary>
/// Provides API endpoints for generating random numbers
/// and retrieving generation history.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class RandomController : ControllerBase
{
    private readonly IGenerationHistoryRepository _historyRepository;

    /// <summary>
    /// Receives the generation-history repository through dependency injection.
    /// </summary>
    public RandomController(
        IGenerationHistoryRepository historyRepository)
    {
        _historyRepository = historyRepository;
    }

    /// <summary>
    /// Generates random numbers and saves the request in history.
    /// </summary>
    [HttpPost("generate")]
    public IActionResult GenerateNumbers(
        [FromBody] GenerateNumbersRequest request)
    {
        // Validate that the minimum does not exceed the maximum.
        if (request.Minimum > request.Maximum)
        {
            return BadRequest("Minimum cannot exceed maximum.");
        }

        // Limit the requested quantity to a maximum of 100.
        if (request.Quantity < 1 || request.Quantity > 100)
        {
            return BadRequest("Quantity must be between 1 and 100.");
        }

        // Generate the requested number of random values.
        var random = Random.Shared;

        var numbers = Enumerable
            .Range(0, request.Quantity)
            .Select(_ => random.Next(
                request.Minimum,
                request.Maximum + 1))
            .ToList();

        // Create a history record for this successful request.
        var historyRecord = new GenerationHistoryRecord
        {
            GenerationId = Guid.NewGuid().ToString("N"),
            Minimum = request.Minimum,
            Maximum = request.Maximum,
            Quantity = numbers.Count,
            Numbers = numbers,
            Timestamp = DateTime.UtcNow
        };

        // Save the record through the history repository.
        _historyRepository.Add(historyRecord);

        // Return the generated numbers and their generation ID.
        return Ok(new
        {
            generationId = historyRecord.GenerationId,
            numbers,
            quantity = numbers.Count,
            minimum = request.Minimum,
            maximum = request.Maximum,
            timestamp = historyRecord.Timestamp
        });
    }

    /// <summary>
    /// Retrieves all previously completed generation requests.
    /// </summary>
    [HttpGet("history")]
    public IActionResult GetHistory()
    {
        // Retrieve the saved records from the repository.
        var history = _historyRepository.GetAll();

        return Ok(history);
    }
}


