using RandomNumberService.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Retrieve the Azure Storage connection string from configuration.
// The value is supplied through .NET User Secrets during local development.
var connectionString = builder.Configuration[
    "AzureStorage:ConnectionString"];

// Ensure the connection string is configured before the application starts.
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Azure Storage connection string is not configured.");
}

// Register Azure Table Storage as the generation-history repository.
// This replaces the previous in-memory repository.
builder.Services.AddSingleton<IGenerationHistoryRepository>(_ =>
    new AzureTableGenerationHistoryRepository(
        connectionString,
        "GenerationHistory"));

// Add OpenAPI support.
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
