
using Azure;
using Azure.Data.Tables;
using RandomNumberService.Models;

namespace RandomNumberService.Services;

/// <summary>
/// Stores and retrieves random-number generation history
/// using Azure Table Storage.
/// </summary>
public class AzureTableGenerationHistoryRepository
    : IGenerationHistoryRepository
{
    private readonly TableClient _tableClient;

    /// <summary>
    /// Initializes the repository using an Azure Table Storage connection.
    /// </summary>
    public AzureTableGenerationHistoryRepository(
        string connectionString,
        string tableName)
    {
        // Create a client that connects to the specified Azure table.
        var serviceClient = new TableServiceClient(connectionString);

        _tableClient = serviceClient.GetTableClient(tableName);

        // Create the table if it does not already exist.
        _tableClient.CreateIfNotExists();
    }

    /// <summary>
    /// Asynchronously saves a generation record to Azure Table Storage.
    /// </summary>
    public async Task AddAsync(GenerationHistoryRecord record)
    {
        // Convert the application model into an Azure Table entity.
        var entity = new TableEntity(
            partitionKey: "GenerationHistory",
            rowKey: record.GenerationId)
        {
            ["Minimum"] = record.Minimum,
            ["Maximum"] = record.Maximum,
            ["Quantity"] = record.Quantity,
            ["Numbers"] = string.Join(",", record.Numbers),
            ["Timestamp"] = record.Timestamp
        };

        // Insert the record into Azure Table Storage.
        await _tableClient.AddEntityAsync(entity);
    }

    /// <summary>
    /// Asynchronously retrieves all generation records from Azure Table Storage.
    /// </summary>
    public async Task<IReadOnlyList<GenerationHistoryRecord>> GetAllAsync()
    {
        var records = new List<GenerationHistoryRecord>();

        // Retrieve all entities from the generation-history partition.
        await foreach (var entity in _tableClient.QueryAsync<TableEntity>(
            filter: $"PartitionKey eq 'GenerationHistory'"))
        {
            // Convert the stored comma-separated numbers back into a list.
            var numbers = entity.GetString("Numbers")?
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(int.Parse)
                .ToList() ?? new List<int>();

            var record = new GenerationHistoryRecord
            {
                GenerationId = entity.RowKey,
                Minimum = entity.GetInt32("Minimum") ?? 0,
                Maximum = entity.GetInt32("Maximum") ?? 0,
                Quantity = entity.GetInt32("Quantity") ?? 0,
                Numbers = numbers,
                Timestamp = entity.GetDateTime("Timestamp") ?? DateTime.MinValue
            };

            records.Add(record);
        }

        // Return the newest generation records first.
        return records
            .OrderByDescending(record => record.Timestamp)
            .ToList();
    }
}
