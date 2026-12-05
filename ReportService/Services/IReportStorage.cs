
using ReportService.Models;

namespace ReportService.Services;

/// <summary>
/// Defines the operations required to store,
/// retrieve, and list generated reports.
/// </summary>
public interface IReportStorage
{
    /// <summary>
    /// Saves a generated report and its metadata.
    /// </summary>
    Task<ReportMetadata> SaveReportAsync(
        string fileName,
        byte[] content,
        int recordCount);

    /// <summary>
    /// Retrieves metadata for all stored reports.
    /// </summary>
    Task<List<ReportMetadata>> ListReportsAsync();

    /// <summary>
    /// Retrieves the contents of a stored report.
    /// Returns null if the report does not exist.
    /// </summary>
    Task<byte[]?> GetReportAsync(string fileName);
}
