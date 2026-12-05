using ReportService.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Register a typed HTTP client for communicating with RandomNumberService.
builder.Services.AddHttpClient<RandomNumberServiceClient>(client =>
{
    // Read the RandomNumberService address from application configuration.
    var serviceUrl = builder.Configuration[
        "ServiceUrls:RandomNumberService"];

    // Configure the base address used for HTTP requests.
    client.BaseAddress = new Uri(serviceUrl
        ?? throw new InvalidOperationException(
            "RandomNumberService URL is not configured."));
});

// Register the CSV report generator for dependency injection.
builder.Services.AddSingleton<CsvReportGenerator>();

// Retrieve the Azure Storage connection string from configuration.
var connectionString = builder.Configuration[
    "AzureStorage:ConnectionString"];

// Ensure the connection string is configured.
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Azure Storage connection string is not configured.");
}

// Register Azure Blob Storage for generated reports.
builder.Services.AddSingleton<IReportStorage>(_ =>
    new AzureBlobReportStorage(
        connectionString,
        "generation-reports"));

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
