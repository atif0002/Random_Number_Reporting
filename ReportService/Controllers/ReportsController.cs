using Microsoft.AspNetCore.Mvc;
using ReportService.Services;

namespace ReportService.Controllers;

/// <summary>
/// Provides API endpoints for generating and managing CSV reports.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    private readonly RandomNumberServiceClient _randomNumberClient;
    private readonly CsvReportGenerator _csvReportGenerator;
    private readonly IReportStorage _reportStorage;

    /// <summary>
    /// Receives the required services through dependency injection.
    /// </summary>
    public ReportsController(
        RandomNumberServiceClient randomNumberClient,
        CsvReportGenerator csvReportGenerator,
        IReportStorage reportStorage)
    {
        _randomNumberClient = randomNumberClient;
        _csvReportGenerator = csvReportGenerator;
        _reportStorage = reportStorage;
    }

    /// <summary>
    /// Retrieves generation history and saves a CSV report.
    /// </summary>
    [HttpPost("generate")]
    public async Task<IActionResult> GenerateReport()
    {
        try
        {
            // Retrieve generation history from RandomNumberService.
            var history = await _randomNumberClient.GetHistoryAsync();

            // Return 404 if there are no records to report.
            if (history.Count == 0)
            {
                return NotFound(
                    "No generation history is available to create a report.");
            }

            // Convert the retrieved history into CSV content.
            var csvContent = _csvReportGenerator.GenerateCsv(history);

            // Create a unique filename using a UTC timestamp.
            var fileName =
                $"GenerationReport_{DateTime.UtcNow:yyyyMMdd_HHmmss_fff}.csv";

            // Save the CSV report and its metadata.
            var metadata = await _reportStorage.SaveReportAsync(
                fileName,
                csvContent,
                history.Count);

            // Return the saved report information.
            return Ok(metadata);
        }
        catch (HttpRequestException)
        {
            // Report that RandomNumberService could not be reached.
            return StatusCode(
                StatusCodes.Status502BadGateway,
                "Unable to retrieve generation history from RandomNumberService.");
        }
    }

    /// <summary>
    /// Retrieves metadata for all previously generated reports.
    /// </summary>
    /// <returns>A list of stored report metadata.</returns>
    [HttpGet]
    public async Task<IActionResult> GetReports()
    {
        // Retrieve the metadata for all reports from the storage service.
        var reports = await _reportStorage.ListReportsAsync();

        // Return the list of reports to the API client.
        return Ok(reports);
    }

    /// <summary>
    /// Downloads a previously generated CSV report.
    /// </summary>
    /// <param name="fileName">The name of the report to download.</param>
    /// <returns>The CSV file, or HTTP 404 if it does not exist.</returns>
    [HttpGet("{fileName}/download")]
    public async Task<IActionResult> DownloadReport(string fileName)
    {
        // Retrieve the requested report from local storage.
        var fileContent = await _reportStorage.GetReportAsync(fileName);

        // Return HTTP 404 if the requested report cannot be found.
        if (fileContent == null)
        {
            return NotFound("The requested report was not found.");
        }

        // Return the CSV content as a downloadable file.
        return File(fileContent, "text/csv", fileName);
    }
}
