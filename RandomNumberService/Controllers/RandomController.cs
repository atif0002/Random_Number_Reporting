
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
    /// Generates random numbers and asynchronously saves the request in history.
    /// </summary>
    [HttpPost("generate")]
    public async Task<IActionResult> GenerateNumbers(
        [FromBody] GenerateNumbersRequest request)
    {
        if (request.Minimum > request.Maximum)
        {
            return BadRequest("Minimum cannot exceed maximum.");
        }

        if (request.Quantity < 1 || request.Quantity > 100)
        {
            return BadRequest("Quantity must be between 1 and 100.");
        }

        var random = Random.Shared;

        var numbers = Enumerable
            .Range(0, request.Quantity)
            .Select(_ => random.Next(
                request.Minimum,
                request.Maximum + 1))
            .ToList();

        var historyRecord = new GenerationHistoryRecord
        {
            GenerationId = Guid.NewGuid().ToString("N"),
            Minimum = request.Minimum,
            Maximum = request.Maximum,
            Quantity = numbers.Count,
            Numbers = numbers,
            Timestamp = DateTime.UtcNow
        };

        // Save the generation record asynchronously.
        await _historyRepository.AddAsync(historyRecord);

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
    /// Asynchronously retrieves all previously completed generation requests.
    /// </summary>
    [HttpGet("history")]
    public async Task<IActionResult> GetHistory()
    {
        var history = await _historyRepository.GetAllAsync();

        return Ok(history);
    }
}
