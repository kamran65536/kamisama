# Orchestration module

Replace `CatalogApi` with the server name. The module discovers the attributed services in its own assembly.

```csharp
using KamiSama.Extensions.DependencyInjection;
using KamiSama.Modules;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace Example.CatalogApi;

public sealed class CatalogApiModule : WebModule
{
    public override void ConfigureServices(IServiceCollection services)
        => services.AutoAddDependenciesFrom<CatalogApiModule>();

    public override Task ApplyConfigurationToAsync(WebApplication app, CancellationToken cancellationToken)
        => Task.CompletedTask;
}

public static class CatalogApiModuleExtensions
{
    extension(ExtendedWebApplicationBuilder builder)
    {
        public ExtendedWebApplicationBuilder AddCatalogApiModule()
            => builder.AddModule<CatalogApiModule>();
    }
}
```
