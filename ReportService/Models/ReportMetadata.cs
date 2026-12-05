
namespace ReportService.Models;

/// <summary>
/// Represents information about a generated CSV report.
/// This metadata helps identify and manage reports stored
/// in Azure Blob Storage.
/// </summary>
public class ReportMetadata
{
    /// <summary>
    /// Gets or sets the name of the generated CSV file.
    /// </summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the date and time when the report was generated.
    /// </summary>
    public DateTime GeneratedAt { get; set; }

    /// <summary>
    /// Gets or sets the number of generation-history records
    /// included in the report.
    /// </summary>
    public int RecordCount { get; set; }

    /// <summary>
    /// Gets or sets the name used to identify the report
    /// in Azure Blob Storage.
    /// </summary>
    public string BlobName { get; set; } = string.Empty;
}
