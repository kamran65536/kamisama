# Configure the Aspire AppHost

Use `AppHost.cs` in `<Solution>.AppHost` to start the local PostgreSQL database, run initialization once and launch the .NET servers that depend on it.

## Set up the host project

Create an executable project beside the server projects. Import [shared project properties](../props.md) and reference the Aspire hosting packages. Match the package versions to your solution.
check the aspire latest version and use it instead of 17.0.2

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <Import Project="../props.xml" />
  <PropertyGroup>
    <OutputType>Exe</OutputType>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Aspire.Hosting.AppHost" Version="17.0.2" />
    <PackageReference Include="Aspire.Hosting.Dotnet" Version="17.0.2" />
    <PackageReference Include="Aspire.Hosting.PostgreSQL" Version="17.0.2" />
  </ItemGroup>
</Project>
```

## Configure AppHost.cs

1. Call `DistributedApplication.CreateBuilder(args)` once. Give each resource a unique name.
2. Add PostgreSQL with `AddPostgres`. Use a solution-specific volume name to keep local data between runs. In `AddDatabase`, pass the Aspire resource name first and the PostgreSQL database name second.
3. Register the [initialization server](../server/initialization-program.md) with `AddDotnetProject`. Supply the path to its `.csproj` relative to the AppHost directory. Use `WaitFor(database)` so initialization starts when the database is ready.
4. Register each API, panel or daemon separately. Pass the database resource to each process that uses it. Use `WaitForCompletion(initializer)` for processes that need initialized data.
5. Call `builder.Build().Run()` after registering all resources.

```csharp
var builder = DistributedApplication.CreateBuilder(args);

var database = builder.AddPostgres("example-postgres")
    .WithDataVolume("example-postgres-data")
    .AddDatabase("example-db", "example_db");

var initializer = builder.AddDotnetProject("example-initializer",
        "../Example.Initialization.Server/Example.Initialization.Server.csproj")
    .WithEnvironment("ASPNETCORE_ENVIRONMENT", "Development")
    .WithEnvironment("database__provider", "postgresql")
    .WithEnvironment("database__connection-string", database)
    .WaitFor(database);

builder.AddDotnetProject("example-api",
        "../Example.Api.Server/Example.Api.Server.csproj")
    .WithEnvironment("ASPNETCORE_ENVIRONMENT", "Development")
    .WithEnvironment("database__provider", "postgresql")
    .WithEnvironment("database__connection-string", database)
    .WithExternalHttpEndpoints()
    .WaitForCompletion(initializer);

builder.AddDotnetProject("example-panel",
        "../Example.ManagementPanel.Server/Example.ManagementPanel.Server.csproj")
    .WithEnvironment("ASPNETCORE_ENVIRONMENT", "Development")
    .WithEnvironment("database__provider", "postgresql")
    .WithEnvironment("database__connection-string", database)
    .WithExternalHttpEndpoints()
    .WaitForCompletion(initializer);

builder.AddDotnetProject("example-daemon",
        "../Example.Daemon.Server/Example.Daemon.Server.csproj")
    .WithEnvironment("ASPNETCORE_ENVIRONMENT", "Development")
    .WithEnvironment("ASPNETCORE_URLS", "http://127.0.0.1:0")
    .WithEnvironment("database__provider", "postgresql")
    .WithEnvironment("database__connection-string", database)
    .WaitForCompletion(initializer);

builder.Build().Run();
```

## Add another server

Copy the block for the matching server type. Replace both the resource name and the project path. Keep only the settings and dependencies that the new project uses.

| Project | Host configuration |
| --- | --- |
| [API](../server/apiserver-program.md) or [panel](../server/panel-program.md) | Use `WithExternalHttpEndpoints()` when the HTTP endpoints should be externally accessible. |
| [Daemon](../server/daemon-program.md) | For an internal web host, bind to loopback with port `0` to select an available port. |
| Database consumer without an initializer | Use `WaitFor(database)` directly. |
| Server independent of the database | Omit the database environment variables and the database startup dependency. |

Use `WithEnvironment` on the project that reads the setting. Double underscores represent configuration sections. For example, `database__connection-string` supplies `database:connection-string`. Pass the Aspire database resource directly so the host supplies the connection string.

## Check startup

Run `dotnet run --project Example.AppHost` from the solution directory after replacing the example project name. In the Aspire dashboard, check that PostgreSQL becomes ready, the initializer exits successfully and the dependent servers start.
