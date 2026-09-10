# Web Azure Storage Portal

Provides blob uploads, text file uploads and customer table insertion with a queue service model.

## Implemented behavior and limitations

Provides blob uploads, text file uploads and customer table insertion with a queue service model.

Queue UI is incomplete; requires Azure services and route/view integration verification. Live database/storage workflows were not exercised because external services and local credentials were not supplied.

## Technology and architecture

- Language: C#.
- Framework: ASP.NET Core MVC.
- Application type: Web application.
- Target framework(s): net8.0.
- Build system: .NET SDK / MSBuild.

HTTP requests flow through controllers/page handlers and their model/service classes.

Entry points: `Program.cs`.

## Important structure

- `Project-CLDV6212-POE.csproj`
- `Project-CLDV6212-POE.sln`
- `Controllers/`
- `Models/`
- `Views/`

## Prerequisites and setup

Install a .NET SDK compatible with the target framework listed above.  Clone the repository and run commands from its root.

### Restore dependencies

```powershell
dotnet restore "Project-CLDV6212-POE.csproj"
```

Declared dependencies:

- `Azure.Data.Tables` 12.9.0
- `Azure.Storage.Blobs` 12.21.2
- `Azure.Storage.Files.Shares` 12.19.1
- `Azure.Storage.Queues` 12.19.1

### Build

```powershell
dotnet build "Project-CLDV6212-POE.csproj"
```

### Tests

No automated test project is included. A successful build is not a functional test.

### Run

```powershell
dotnet run --project "Project-CLDV6212-POE.csproj" --no-launch-profile
```

## Environment and local configuration

- `AzureFileStorage__AccountKey`: supply a local value.
- `AzureFileStorage__AccountName`: supply a local value.
- `AzureFileStorage__FileShareName`: supply a local value.
- `AzureQueueSettings__QueueName`: supply a local value.
- `AzureStorage__ConnectionString`: supply a local value.
- `ConnectionStrings__AzureBlobStorage`: supply a local value.
- `ConnectionStrings__AzureQueueConnectionString`: supply a local value.

Configuration files: `appsettings.Development.json`, `appsettings.json`. Replace placeholder values locally; use environment variables for secret values. ASP.NET Core maps double underscores in environment variable names to nested configuration keys.

Example (PowerShell):

```powershell
$env:AzureFileStorage__AccountKey = "REPLACE_WITH_LOCAL_CONFIGURATION"
$env:AzureFileStorage__AccountName = "REPLACE_WITH_LOCAL_CONFIGURATION"
$env:AzureFileStorage__FileShareName = "REPLACE_WITH_LOCAL_CONFIGURATION"
$env:AzureQueueSettings__QueueName = "REPLACE_WITH_LOCAL_CONFIGURATION"
$env:AzureStorage__ConnectionString = "REPLACE_WITH_LOCAL_CONFIGURATION"
$env:ConnectionStrings__AzureBlobStorage = "REPLACE_WITH_LOCAL_CONFIGURATION"
$env:ConnectionStrings__AzureQueueConnectionString = "REPLACE_WITH_LOCAL_CONFIGURATION"
```

## Database, datasets and external systems

No external dataset or database is required; sample data is defined in source.

Azure integration requires the configured storage account/resources. Storage functions and queue/table code create resources only where their source explicitly calls CreateIfNotExists. Azure Files shares must already exist. No production services were invoked during verification.

## Verification

Build passed but no meaningful tests exist. Verified on Windows on 2026-09-10 using the declared project files. No automated test suite was present; compilation alone does not prove runtime behavior.

Repairs made in the sanitized copy:

- Correct stale Razor model namespace.
- Remove namespace incorrectly used as a Razor model type.
- Bind the existing customer view model.
- Register file services before building the container; correct the queue configuration key.
- Correct upload guard and resolve the supplied blob form.
- Resolve the supplied file-upload view.
- Resolve the supplied customer creation and success views.

## Security and privacy

Original Git metadata, build output, dependency caches, user settings, deployment profiles and private signing material are excluded. Machine-specific configuration, embedded credentials and personal identifiers were removed or replaced where present. Required source, designer resources, migrations and assets remain in their original relative structure except privacy-safe identifier substitutions and companion-test grouping. Populate local credentials through the configuration described above; never commit real secrets. The ignore rules exclude local secret files. Third-party frontend assets are retained where the pages depend on them and marked as vendored.
