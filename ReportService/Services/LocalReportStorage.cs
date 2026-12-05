
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using ReportService.Models;

namespace ReportService.Services;

/// <summary>
/// Stores generated CSV reports and their metadata
/// in a local directory.
/// </summary>
public class LocalReportStorage : IReportStorage
{
    private readonly string _storagePath;

    /// <summary>
    /// Sets the directory where generated reports will be stored.
    /// </summary>
    public LocalReportStorage(IWebHostEnvironment environment)
    {
        _storagePath = Path.Combine(
            environment.ContentRootPath,
            "StoredReports");
    }

    /// <summary>
    /// Saves a CSV report and its metadata.
    /// </summary>
    public async Task<ReportMetadata> SaveReportAsync(
        string fileName,
        byte[] content,
        int recordCount)
    {
        // Ensure the supplied filename cannot contain a directory path.
        if (string.IsNullOrWhiteSpace(fileName) ||
            Path.GetFileName(fileName) != fileName)
        {
            throw new ArgumentException("Invalid report filename.");
        }

        // Create the storage directory if it does not exist.
        Directory.CreateDirectory(_storagePath);

        // Determine the paths for the CSV file and its metadata.
        var filePath = Path.Combine(_storagePath, fileName);
        var metadataPath = filePath + ".json";

        // Save the CSV report to local storage.
        await File.WriteAllBytesAsync(filePath, content);

        // Create metadata describing the saved report.
        var metadata = new ReportMetadata
        {
            FileName = fileName,
            GeneratedAt = DateTime.UtcNow,
            RecordCount = recordCount,
            BlobName = fileName
        };

        // Save the metadata alongside the CSV file.
        var metadataJson = JsonSerializer.Serialize(metadata);
        await File.WriteAllTextAsync(metadataPath, metadataJson);

        return metadata;
    }

    /// <summary>
    /// Retrieves metadata for all stored reports.
    /// </summary>
    public async Task<List<ReportMetadata>> ListReportsAsync()
    {
        var reports = new List<ReportMetadata>();

        // Return an empty list if the storage directory does not exist.
        if (!Directory.Exists(_storagePath))
        {
            return reports;
        }

        // Find all stored CSV files.
        var csvFiles = Directory.GetFiles(_storagePath, "*.csv");

        foreach (var filePath in csvFiles)
        {
            var metadataPath = filePath + ".json";

            // Read the metadata associated with each CSV file.
            if (File.Exists(metadataPath))
            {
                var metadataJson =
                    await File.ReadAllTextAsync(metadataPath);

                var metadata =
                    JsonSerializer.Deserialize<ReportMetadata>(metadataJson);

                if (metadata != null)
                {
                    reports.Add(metadata);
                }
            }
        }

        return reports;
    }

    /// <summary>
    /// Retrieves a stored CSV report by filename.
    /// </summary>
    public async Task<byte[]?> GetReportAsync(string fileName)
    {
        // Ensure the supplied filename cannot contain a directory path.
        if (string.IsNullOrWhiteSpace(fileName) ||
            Path.GetFileName(fileName) != fileName)
        {
            return null;
        }

        var filePath = Path.Combine(_storagePath, fileName);

        // Return null if the requested report does not exist.
        if (!File.Exists(filePath))
        {
            return null;
        }

        // Read and return the stored report contents.
        return await File.ReadAllBytesAsync(filePath);
    }
}
