using System.Text.Json;
using Azure.Storage.Blobs;
using ReportService.Models;
using ReportService.Services;

/// <summary>
/// Stores generated CSV reports and their metadata
/// in Azure Blob Storage.
/// </summary>
public class AzureBlobReportStorage : IReportStorage
{
    private readonly BlobContainerClient _containerClient;

    /// <summary>
    /// Initializes the Azure Blob Storage container.
    /// </summary>
    public AzureBlobReportStorage(
        string connectionString,
        string containerName)
    {
        // Create a client for the Azure Storage account.
        var blobServiceClient =
            new BlobServiceClient(connectionString);

        // Obtain a client for the reports container.
        _containerClient =
            blobServiceClient.GetBlobContainerClient(containerName);

        // Create the container if it does not already exist.
        _containerClient.CreateIfNotExists();
    }

    /// <summary>
    /// Saves a CSV report and its metadata to Azure Blob Storage.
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

        // Create a blob reference for the CSV report.
        var reportBlob = _containerClient.GetBlobClient(fileName);

        // Upload the CSV report, replacing an existing blob if necessary.
        using (var stream = new MemoryStream(content))
        {
            await reportBlob.UploadAsync(stream, overwrite: true);
        }

        // Create metadata describing the saved report.
        var metadata = new ReportMetadata
        {
            FileName = fileName,
            GeneratedAt = DateTime.UtcNow,
            RecordCount = recordCount,
            BlobName = fileName
        };

        // Create a separate blob for the report metadata.
        var metadataBlob = _containerClient.GetBlobClient(
            fileName + ".json");

        var metadataJson = JsonSerializer.Serialize(metadata);
        using (var metadataStream = new MemoryStream(
            System.Text.Encoding.UTF8.GetBytes(metadataJson)))
        {
            await metadataBlob.UploadAsync(
                metadataStream,
                overwrite: true);
        }

        return metadata;
    }

    /// <summary>
    /// Retrieves metadata for all stored reports.
    /// </summary>
    public async Task<List<ReportMetadata>> ListReportsAsync()
    {
        var metadataBlobNames = new List<string>();

        // Retrieve metadata blobs from the reports container.
        await foreach (var blobItem in _containerClient.GetBlobsAsync())
        {
            // Process only JSON metadata files associated with reports.
            if (!blobItem.Name.EndsWith(
                ".csv.json",
                StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            metadataBlobNames.Add(blobItem.Name);
        }

        // Download all metadata files concurrently.
        var downloadTasks = metadataBlobNames.Select(async blobName =>
        {
            var metadataBlob = _containerClient.GetBlobClient(blobName);

            var download = await metadataBlob.DownloadContentAsync();

            var metadataJson = download.Value.Content.ToString();

            return JsonSerializer.Deserialize<ReportMetadata>(metadataJson);
        });

        var metadataResults = await Task.WhenAll(downloadTasks);

        // Exclude any metadata files that could not be deserialized.
        return metadataResults
            .Where(metadata => metadata != null)
            .Select(metadata => metadata!)
            .ToList();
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

        var reportBlob = _containerClient.GetBlobClient(fileName);

        // Return null if the requested report does not exist.
        if (!await reportBlob.ExistsAsync())
        {
            return null;
        }

        // Download and return the CSV report contents.
        var download = await reportBlob.DownloadContentAsync();

        return download.Value.Content.ToArray();
    }
}
