# CST8915 – Assignment 2
## Development Log

### Project: Random Number Reporting System

**Technology stack**
- C# / .NET 10
- ASP.NET Core Web API
- Visual Studio Code
- Postman
- Azure Table Storage (planned)
- Azure Blob Storage (planned)

---

### Activity 1 – Development Environment Setup

**Objective:** Prepare the development environment for building C# microservices.

**Activities completed:**
- Installed .NET SDK 10.0.404.
- Installed the C# development extension in Visual Studio Code.
- Verified that the development environment was ready for .NET application development.

**Evidence:**
- Screenshot 1: .NET SDK installation/version.
- Screenshot 2: C# extension installed in VS Code.

### Activity 2 – Solution and Project Creation

**Objective:** Establish the initial structure of the application.

**Activities completed:**
- Created the solution `RandomNumberReporting.sln`.
- Created the `RandomNumberService` ASP.NET Core Web API project.
- Created the `ReportService` ASP.NET Core Web API project.
- Added both projects to the solution.
- Built the solution successfully using the .NET CLI.
- Removed the default WeatherForecast sample files.

**Evidence:**
- Screenshot 3: Solution and project structure in VS Code.
- Screenshot 4: Successful solution build.

### Activity 3 – Random Number API Implementation

**Objective:** Implement an API endpoint that generates random numbers based on user-provided parameters.

**Activities completed:**
- Created the `GenerateNumbersRequest` model to represent incoming API request data.
- Created the `RandomController` API controller.
- Implemented the `POST /api/random/generate` endpoint.
- Added input validation to ensure:
  - Minimum value does not exceed maximum value.
  - Quantity is between 1 and 100.
- Implemented random number generation and JSON response handling.

**Evidence:**
- Screenshot 5: `GenerateNumbersRequest.cs`.
- Screenshot 6: `RandomController.cs`.

### Activity 4 – API Testing with Postman

**Objective:** Verify that the RandomNumberService API behaves as expected.

**Activities completed:**
- Installed Postman and authenticated using a Google account.
- Configured the Postman Desktop Agent to allow requests to the locally running API.
- Started the RandomNumberService using the .NET CLI.
- Tested valid input using HTTP POST.
- Confirmed that the API returned HTTP 200 OK and five random numbers between 1 and 100.
- Tested invalid input where the minimum exceeded the maximum.
- Confirmed that the API returned HTTP 400 Bad Request with the expected validation message.

**Test results:**

| Test | Expected Result | Actual Result |
|---|---|---|
| Valid input | 200 OK with five random numbers | Passed |
| Minimum greater than maximum | 400 Bad Request | Passed |

**Evidence:**
- Screenshot 7: Successful Postman request (200 OK).
- Screenshot 8: Invalid input test (400 Bad Request).

---

### Activity 5 – ReportService Project Preparation

**Objective:** Prepare the second microservice for report generation and management.

**Activities completed:**
- Examined the default ASP.NET Core Web API startup configuration in `Program.cs`.
- Reviewed the application builder, dependency registration, OpenAPI configuration, HTTP request pipeline, and application startup.
- Identified the default WeatherForecast sample controller as unnecessary for the application.
- Removed the default WeatherForecast sample files in preparation for implementing reporting functionality.

**Design decision:**

ReportService will be responsible for retrieving generation history from RandomNumberService, generating CSV reports, and managing report files. It will communicate with RandomNumberService through HTTP and eventually use Azure Blob Storage for report persistence.

---

### Activity 6 – ReportService Data Model Design

**Objective:** Establish the data structures required for generating and managing CSV reports.

**Activities completed:**
- Created the `ReportMetadata` model to represent information about generated reports.
- Defined report properties including filename, generation timestamp, record count, and blob name.
- Created the `GenerationHistoryRecord` model to represent individual random-number generation events.
- Defined the generation-history properties: unique identifier, minimum, maximum, quantity, generated numbers, and timestamp.
- Added XML documentation comments to explain the purpose of the classes and their properties.
- Successfully built the solution after introducing both models.

**Design decisions:**
- ReportService will retrieve generation history from RandomNumberService rather than generating random numbers itself.
- Each generation event will be represented as a separate history record.
- ReportService will convert the retrieved records into CSV format.
- Report metadata will be used to identify and manage generated report files.

**Verification:** The complete .NET solution compiled successfully after adding both models.

---

### Activity 7 – Random Number Generation History

**Implementation:**
- Created `GenerationHistoryRecord` model to represent each successful random-number generation request.
- Created `IGenerationHistoryRepository` interface to define history storage and retrieval operations.
- Implemented `InMemoryGenerationHistoryRepository` as temporary storage.
- Registered the repository using ASP.NET Core dependency injection with Singleton lifetime.
- Updated `RandomController` to save each successful generation request and expose a history retrieval endpoint.

**API Endpoints:**
- `POST /api/random/generate` – generates random numbers and saves a corresponding history record.
- `GET /api/random/history` – retrieves previously generated records.

**Testing and Verification:**
- Successfully built the solution.
- Tested both endpoints using Postman; both returned HTTP 200 OK.
- Generated multiple sets of random numbers and confirmed that each request created a separate history record.
- Retrieved the history and verified that previously generated records were returned.

**Design Decision:**
In-memory storage is being used temporarily to develop and test the API locally without provisioning Azure resources. It will later be replaced with Azure Table Storage to provide persistent, managed storage.

**Outcome:** RandomNumberService now supports random-number generation and history retrieval.

---

### Activity 8 – Report Generation and Local Report Storage

**Implementation:**
- Created `GenerationHistoryRecord` model in ReportService to represent generation-history records retrieved from RandomNumberService.
- Created `RandomNumberServiceClient` to communicate with RandomNumberService using HTTP.
- Configured a typed HTTP client through ASP.NET Core dependency injection.
- Created `CsvReportGenerator` to convert retrieved generation history into CSV reports.
- Created `ReportMetadata` model to represent information about each generated report.
- Created `IReportStorage` interface to define report-saving, listing, and retrieval operations.
- Implemented `LocalReportStorage` to save CSV reports and their metadata as local files.
- Registered the report generator and local storage implementation using ASP.NET Core dependency injection.
- Updated `ReportsController` to retrieve generation history, generate CSV reports, and save the reports with their metadata.

**API Endpoints:**
- `POST /api/reports/generate` – retrieves generation history from RandomNumberService, generates a CSV report, and saves the report and its metadata.

**Testing and Verification:**
- Successfully built the solution after implementing the report-generation and storage components.
- Tested the report-generation endpoint using Postman.
- Initially received HTTP 404 because no generation history was available.
- Generated random numbers using RandomNumberService and verified that the history endpoint returned records.
- Retested report generation successfully; the endpoint returned HTTP 200 OK with report metadata.
- Verified that both the CSV report and corresponding JSON metadata file were created in the `StoredReports` directory.
- Captured screenshots documenting successful random-number generation, report generation, and local report storage.

**Design Decision:**

Local file storage is being used temporarily to develop and test report-generation functionality without provisioning Azure resources. The `IReportStorage` abstraction separates report-management operations from the storage implementation. This will allow the local implementation to be replaced with Azure Blob Storage later.

**Outcome:** ReportService can now retrieve generation history from RandomNumberService, generate CSV reports, and save the reports and associated metadata locally for subsequent retrieval.

---

### Activity 9 – Report Listing and Downloading

**Implementation:**
- Updated `ReportsController` to implement an endpoint for retrieving previously generated reports.
- Implemented the `GET /api/reports` endpoint to retrieve report metadata through the `IReportStorage` interface.
- Implemented the `GET /api/reports/{fileName}/download` endpoint to retrieve and download a previously stored CSV report.
- Used the existing `LocalReportStorage` implementation to retrieve stored report metadata and file contents.

**API Endpoints:**
- `GET /api/reports` – retrieves a list of previously generated reports and their associated metadata.
- `GET /api/reports/{fileName}/download` – downloads a previously stored CSV report using its filename.

**Testing and Verification:**
- Successfully built the solution after implementing both endpoints.
- Started both microservices and tested the report-listing endpoint using Postman; it returned HTTP 200 OK with the previously stored report metadata.
- Tested the report-download endpoint using Postman; the valid report request returned HTTP 200 OK.
- Tested downloading the CSV report through a web browser and verified that the file was successfully downloaded to the local Downloads folder.
- Tested a request for a non-existent report; the endpoint correctly returned HTTP 404 Not Found.
- Verified that report listing and downloading continue to work with previously saved local report files.

**Design Decision:**

The report-listing and downloading operations use the `IReportStorage` abstraction rather than accessing the local file system directly through the controller. This maintains separation between API functionality and storage implementation, allowing the local storage implementation to be replaced with Azure Blob Storage without redesigning the report-management endpoints.

**Outcome:** ReportService now supports the complete local report-management workflow: generating reports, saving them for later retrieval, listing previously generated reports, and downloading stored CSV reports.

---

## Activity 10 – Asynchronous Repository Operations and Regression Testing

**Objective:** Prepare the RandomNumberService data-access layer for Azure Table Storage integration by introducing asynchronous repository operations.

**Implementation:**
- Updated `IGenerationHistoryRepository` to define `AddAsync()` and `GetAllAsync()`.
- Updated `InMemoryGenerationHistoryRepository` to implement the asynchronous interface.
- Updated `RandomController` to use asynchronous API actions and await repository operations.
- Preserved the existing API endpoints and response structures.

**Testing:**
- Successfully built the complete solution.
- Tested random number generation using Postman.
- Tested generation-history retrieval using Postman.
- Tested report generation through ReportService.
- All three API tests returned successful responses.

**Outcome:** Both microservices continue to function correctly after the asynchronous changes. The repository abstraction is now prepared for integration with Azure Table Storage.

**Next step:** Implement Azure Table Storage as the persistent generation-history repository.

---

## Activity 11 – Azure Table Storage Integration and Persistence Testing

**Objective:** Replace the in-memory generation-history repository with Azure Table Storage to provide persistent cloud-based data storage for RandomNumberService. Establish a programmatic connection between the locally developed .NET application and Azure using the Azure SDK for .NET.

**Implementation:**
- Provisioned an Azure Storage Account named `cst8915randomreport` through the Azure Portal, using General-purpose v2, Standard performance, and Locally Redundant Storage (LRS).
- Created an Azure Table named `GenerationHistory` within the storage account through the Azure Portal.
- Retrieved the storage account connection string from the Access Keys section of the Azure Portal.
- Installed the `Azure.Data.Tables` NuGet package in the RandomNumberService project to enable communication with Azure Table Storage through the .NET SDK.
- Initialized .NET User Secrets using `dotnet user-secrets init` to establish secure local storage for application credentials.
- Stored the Azure Storage connection string using `dotnet user-secrets set`, avoiding hardcoding credentials in the application source code or configuration files committed to GitHub.
- Created `AzureTableGenerationHistoryRepository.cs`, implementing the existing `IGenerationHistoryRepository` interface.
- Implemented the connection to Azure Table Storage using `TableServiceClient`, initialized with the connection string retrieved from application configuration.
- Used `GetTableClient()` to obtain a client for the `GenerationHistory` table and `CreateIfNotExists()` to ensure that the table exists.
- Implemented asynchronous record insertion using `AddEntityAsync()`. Application generation-history records were converted into Azure `TableEntity` objects, using `PartitionKey` and `RowKey` to identify individual records.
- Stored the generation ID, minimum and maximum values, quantity, generated numbers, and timestamp as table properties.
- Implemented asynchronous retrieval using `QueryAsync()` to retrieve stored entities and convert them back into the application's `GenerationHistoryRecord` model.
- Updated `Program.cs` to retrieve the connection string through `builder.Configuration` and register `AzureTableGenerationHistoryRepository` through dependency injection, replacing `InMemoryGenerationHistoryRepository`.
- Preserved the existing repository interface and API endpoints, allowing the controller to interact with Azure-backed storage without requiring changes to its data-access contract.

**Testing:**
- Successfully built the complete .NET solution after integrating Azure Table Storage.
- Started RandomNumberService locally and submitted a random-number generation request through Postman using `POST /api/random/generate`.
- Received HTTP 200 OK, confirming successful generation and submission of the record.
- Retrieved generation history through `GET /api/random/history` and confirmed that the generated record was returned with the expected generation ID and values.
- Stopped and restarted RandomNumberService, then repeated the history retrieval request. The previously generated record remained available with the same generation ID and numbers, verifying persistence beyond the application's runtime.
- Independently inspected the `GenerationHistory` table through Azure Portal's Storage browser and confirmed that the actual entity had been stored successfully.
- Verified that the stored PartitionKey, RowKey, minimum, maximum, quantity, generated numbers, and timestamp corresponded to the values returned by the application through Postman.

**Outcome:** Successfully integrated Azure Table Storage with RandomNumberService using the Azure SDK for .NET. The application now stores and retrieves generation-history records directly from a managed Azure storage service instead of relying on temporary in-memory storage. This implementation demonstrates the programmatic integration of a locally developed .NET microservice with a cloud-managed data service, extending the manual Azure Portal storage operations practiced in the course. Persistence was verified through application restart testing and independent inspection of the stored entity in Azure Portal.

**Next step:** Integrate Azure Blob Storage with ReportService to store, list, and retrieve generated CSV reports using a second managed Azure storage service.

---

## Activity 12 – Azure Blob Storage Integration and Persistence Testing

**Objective:** Replace local report-file storage with Azure Blob Storage to provide persistent cloud-based storage for generated CSV reports and their associated metadata. Integrate ReportService with Azure using the Azure Storage SDK for .NET.

**Implementation:**
- Installed the `Azure.Storage.Blobs` NuGet package (version 12.30.2) in the ReportService project.
- Initialized .NET User Secrets separately for ReportService.
- Stored the Azure Storage connection string securely using `dotnet user-secrets set`, avoiding hardcoding credentials in application source code or configuration files.
- Created `AzureBlobReportStorage.cs`, implementing the existing `IReportStorage` interface.
- Established a connection to the Azure Storage account using `BlobServiceClient`.
- Configured the application to use the `generation-reports` container through `GetBlobContainerClient()`.
- Implemented `CreateIfNotExists()` to ensure that the reports container is available.
- Implemented asynchronous CSV report uploads using `UploadAsync()`.
- Preserved the existing metadata structure by serializing each report's metadata into JSON and uploading it as a separate blob alongside the CSV report.
- Implemented report listing using `GetBlobsAsync()` to retrieve metadata blobs from the Azure container.
- Implemented metadata retrieval by downloading and deserializing the JSON metadata associated with each report.
- Implemented report downloads using `GetBlobClient()`, `ExistsAsync()`, and `DownloadContentAsync()`.
- Preserved filename validation to prevent directory paths from being supplied as report filenames.
- Updated `Program.cs` to retrieve the Azure Storage connection string through application configuration and register `AzureBlobReportStorage` through dependency injection, replacing `LocalReportStorage` as the active storage implementation.
- Retained `LocalReportStorage.cs` as the original local-storage implementation for comparison.

**Testing:**
- Successfully built the complete .NET solution after implementing Azure Blob Storage.
- Started RandomNumberService and ReportService locally and confirmed that both services were operational.
- Submitted a report-generation request through Postman using `POST /api/reports/generate` and received HTTP 200 OK.
- Independently inspected the `generation-reports` container through Azure Portal and confirmed that both the generated CSV report and its corresponding JSON metadata file had been uploaded.
- Opened the stored CSV blob in Azure Portal and verified its generation ID, minimum, maximum, quantity, generated numbers, and timestamp.
- Submitted `GET /api/reports` through Postman and received HTTP 200 OK with the expected report metadata retrieved from Azure Blob Storage.
- Submitted a report-download request using `GET /api/reports/{fileName}/download` and received HTTP 200 OK with the expected CSV contents.
- Used Chrome to download the CSV through the API endpoint and verified that the downloaded file contained the expected report data.
- Stopped and restarted ReportService and repeated the report-listing and download tests.
- Confirmed that the previously generated report remained available after the service restart and that the downloaded CSV contents remained unchanged.

**Outcome:** Successfully integrated Azure Blob Storage with ReportService using the Azure SDK for .NET. The service now stores CSV reports and their associated JSON metadata in a managed Azure storage container. Report listing and downloading operate against Azure Blob Storage, and persistence was verified by restarting ReportService and retrieving the previously stored report. Together with the Azure Table Storage integration completed in Activity 11, both microservices now use separate Azure-managed storage services while the application services run locally.

**Next step:** Evaluate performance optimization opportunities and conduct load testing to assess application behavior under different request volumes and workloads.

---

## Activity 13 – Concurrent Load Testing and Performance Evaluation

**Objective:**

Evaluate the ability of ReportService to handle multiple simultaneous requests when retrieving report metadata from Azure Blob Storage. The objective was to conduct controlled load tests at different concurrency levels and observe response success and batch completion times.

**Implementation:**

- Created a PowerShell script named `Concurrent-Load-Test.ps1` in the project root.
- Used .NET `HttpClient` to send concurrent GET requests to the ReportService endpoint: `http://localhost:5153/api/reports`.
- Tested three concurrency levels: 1, 5 and 10 simultaneous requests.
- Conducted three recorded test rounds using the existing dataset of 10 reports in Azure Blob Storage.
- The script recorded the number of successful HTTP responses and the total time required for each request batch to complete.
- No additional reports or Azure storage resources were created during this exercise.

**Testing and Results:**

The following results were recorded:

| Concurrent Requests | Round 1 | Round 2 | Round 3 |
|---|---:|---:|---:|
| 1 | 0.815 s | 0.767 s | 0.267 s |
| 5 | 0.710 s | 0.596 s | 0.275 s |
| 10 | 0.268 s | 0.432 s | 0.276 s |

All requests completed successfully, resulting in 48 successful responses out of 48 requests across the three rounds.

The average batch completion times were:

- 1 concurrent request: 0.616 seconds
- 5 concurrent requests: 0.527 seconds
- 10 concurrent requests: 0.325 seconds

**Observations and Analysis:**

- ReportService successfully handled all tested concurrency levels without any failed HTTP responses.
- The endpoint remained functional when handling up to 10 simultaneous requests.
- Batch completion times varied between test rounds, indicating that factors such as application warm-up, connection reuse, local system activity and network timing may have influenced the measurements.
- The lower average batch completion time observed at 10 concurrent requests should not be interpreted as evidence that increasing concurrency makes the application faster.
- The exercise represents a small-scale concurrency test rather than a comprehensive stress test or a determination of the application's maximum capacity.

**Outcome:**

Concurrent load testing was completed successfully. The results demonstrate that ReportService handled the tested request batches reliably under the selected conditions. The measurements and observations were compiled into a separate analytical report titled `CST8915_Concurrent_Load_Test_Analysis.docx`.

The PowerShell script and execution screenshots provide supporting evidence for the test procedure and results.

**Next Step:**

Perform final technical verification of the complete solution, review the project files, and commit the completed implementation and testing evidence to GitHub.

---

## Activity 14 – Final Technical Verification and End-to-End Testing

**Objective:**

Perform final technical verification of the two-microservice application to confirm that both services build and run successfully, communicate correctly, and maintain data persistence through Azure Table Storage and Azure Blob Storage.

**Implementation:**

- Reviewed the Git working tree and confirmed that there were no uncommitted changes before beginning final verification.
- Successfully built both `RandomNumberService` and `ReportService` using the .NET CLI.
- Started both microservices locally:
  - RandomNumberService: `http://localhost:5254`
  - ReportService: `http://localhost:5153`
- Restored the Postman Desktop application to resolve a local application startup issue and recovered the existing API collection.
- Used Postman to perform the final API verification of both microservices.

**Testing and Verification:**

The following tests were successfully completed:

1. **Microservice Build Verification:** Both projects compiled successfully without build errors.
2. **Service Startup:** Both microservices started successfully and listened on their configured localhost ports.
3. **Report Generation:** Submitted a POST request to `POST /api/reports/generate`. ReportService successfully communicated with RandomNumberService and returned HTTP 200 OK.
4. **Report Listing:** Submitted a GET request to `GET /api/reports`. The endpoint returned HTTP 200 OK and listed 11 previously generated reports.
5. **Report Download:** Retrieved an existing CSV report using `GET /api/reports/{fileName}/download`. The endpoint returned HTTP 200 OK and successfully returned the CSV contents.
6. **Generation History Retrieval:** Submitted a GET request to `GET /api/random/history`. The endpoint returned HTTP 200 OK and successfully retrieved the existing generation-history record.
7. **Azure Table Storage Persistence:** Restarted RandomNumberService and repeated the history retrieval request. The previously stored generation-history record remained available.
8. **Azure Blob Storage Persistence:** Restarted ReportService and repeated the report-listing request. All 11 previously generated reports remained available.

**Observations and Analysis:**

- Both microservices operated successfully after rebuilding and restarting.
- Communication between ReportService and RandomNumberService was verified through successful report generation.
- Data persisted independently of the application processes, confirming successful integration with the respective Azure managed storage services.
- Azure Portal verification confirmed the presence of the `GenerationHistory` table and its generation-history entity.
- The Azure Storage Account also contained the `generation-reports` Blob container and the stored report objects.
- The Table Storage entity count remained at one because the verification process generated additional reports using the existing generation-history record rather than creating additional random-number generation records.
- The report count increased to 11 following the additional report generated during final verification.

**Outcome:**

Final technical verification was completed successfully. Both microservices built and started without errors, all tested API operations returned successful responses, and data persistence was confirmed after restarting both services.

The results demonstrate that the application is functioning as intended, with Azure Table Storage maintaining random-number generation history and Azure Blob Storage maintaining generated reports.

**Next Step:**

Capture and organize the final technical verification screenshots, commit and push the supporting evidence to GitHub, and subsequently clean up the Azure resources before preparing the final assignment report.

---