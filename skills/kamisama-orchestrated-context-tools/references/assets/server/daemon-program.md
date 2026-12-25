# Daemon startup

Replace the job type, module and provider with the ones registered by the daemon. This host excerpt assumes the polling contract is registered by the daemon’s orchestration layer. The [hosted service](hostedservice.md) uses [typed options](options.md).

```csharp
using Example.Daemon.Server;
using Example.Daemon.Server.HostedServices;
using Example.Catalog;
using KamiSama.Modules;

var web = WebApplication.CreateBuilder(args);
web.AddServiceDefaults();
web.Services.Configure<DaemonOptions>(web.Configuration.GetSection("daemon"));
web.Services.AddHostedService<PollItemsHostedService>();
var builder = web.Extend()
    .AddCatalogModule(web.Configuration.GetSection("database"), provider => provider.AddPostgresql());
var app = await builder.BuildAsync(CancellationToken.None);
app.MapDefaultEndpoints();
await app.RunAsync();
```
