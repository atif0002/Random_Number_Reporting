
using System.Text;
using ReportService.Models;

namespace ReportService.Services;

/// <summary>
/// Converts random-number generation history into CSV reports.
/// </summary>
public class CsvReportGenerator
{
    /// <summary>
    /// Generates CSV content from a collection of history records.
    /// </summary>
    public byte[] GenerateCsv(
        IReadOnlyList<GenerationHistoryRecord> records)
    {
        // Create a text builder to construct the CSV content.
        var csv = new StringBuilder();

        // Add the CSV column headings.
        csv.AppendLine(
            "GenerationId,Minimum,Maximum,Quantity,Numbers,Timestamp");

        // Add each generation-history record as a CSV row.
        foreach (var record in records)
        {
            var numbers = string.Join(";", record.Numbers);

            csv.AppendLine(
                $"{record.GenerationId}," +
                $"{record.Minimum}," +
                $"{record.Maximum}," +
                $"{record.Quantity}," +
                $"\"{numbers}\"," +
                $"{record.Timestamp:O}");
        }

        // Convert the completed CSV text into UTF-8 bytes.
        return Encoding.UTF8.GetBytes(csv.ToString());
    }
}
