# Run an initializer once

The initialization server runs database initializers once and exits. Register the dependencies needed by each initializer here. Database initializers previously placed in `Solution.Bootstrap` belong here. Each [panel server](panel-program.md) owns its runtime module registration.

This excerpt runs a single [database initializer](initializers.md). Change the module, configuration keys and initializer together. When several initializers are required, call them in dependency order.

```csharp
using Example.Initialization.Server.Initializers;
using KamiSama.Modules;
using KamiSama.Modules.Locations;
using KamiSama.Repositories.Initialization;

var web = WebApplication.CreateBuilder(args);
web.AddServiceDefaults();
var configuration = web.Configuration;
web.Services.AddScoped<LocationsInitializer>();
var locationsOptions = configuration.GetSection("initialization:locations")
    .Get<DataInitializationOptions>() ?? new();

var builder = web.Extend()
    .AddLocationsModule(configuration.GetSection("locations"), configuration.GetSection("database"),
        provider => provider.AddPostgresql());

await using var app = await builder.BuildAsync(CancellationToken.None);
await using var scope = app.Services.CreateAsyncScope();
await scope.ServiceProvider.GetRequiredService<LocationsInitializer>()
    .InitializeAsync(locationsOptions, CancellationToken.None);
```

No dedicated initialization template or new template parameter is established by this document. Do not invent one or claim that an existing template already generates this structure.
