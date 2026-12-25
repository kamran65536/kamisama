# Server options

Define `<ServerName>Options` in the server’s Core project. Replace `CatalogApi` with the server name. Include only settings defined by the module configuration and give every setting a default value.

```csharp
using Microsoft.Extensions.Configuration;

namespace Example.CatalogApi;

/// <summary>
/// Configures the catalog API's orchestration services.
/// </summary>
internal class CatalogApiOptions
{
    /// <summary>
    /// Gets or sets the maximum number of items returned per page.
    /// </summary>
    [ConfigurationKeyName("max-page-size")]
    public int MaxPageSize { get; set; } = 50;
}
```

Use `ConfigurationKeyName` when the configuration key differs from the property name. Here, `max-page-size` binds to `MaxPageSize`.

For a [server module](webmodule.md) with settings, accept `IConfigurationSection moduleSection` in its constructor. Pass the section when constructing the module and bind it inside `ConfigureServices`.

```csharp
services.Configure<CatalogApiOptions>(moduleSection);
```

## Daemon options

This example binds the daemon’s polling interval and page size. Adjust the defaults to match the job.

```csharp
namespace Example.Daemon.Server;

/// <summary>
/// Configures the daemon's polling job.
/// </summary>
internal class DaemonOptions
{
    /// <summary>
    /// Gets or sets the interval between polls in seconds.
    /// </summary>
    public int PollingIntervalSeconds { get; set; } = 5;

    /// <summary>
    /// Gets or sets the number of items requested per page.
    /// </summary>
    public int PageSize { get; set; } = 50;
}
```

Bind the section before registering the hosted service.

```csharp
web.Services.Configure<DaemonOptions>(web.Configuration.GetSection("daemon"));
```
