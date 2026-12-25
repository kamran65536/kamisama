# External service registration



```csharp
using Example.Externals.Conversion.Services;
using KamiSama.Modules;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace Example.Externals.Conversion;

public sealed class ConversionServicesModule : WebModule
{
    public override void ConfigureServices(IServiceCollection services)
    {
        services.AutoAddDependenciesFrom<ConversionServicesModule>();
    }

    public override Task ApplyConfigurationToAsync(WebApplication app, CancellationToken cancellationToken)
        => Task.CompletedTask;
}
```
