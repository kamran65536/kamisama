# Configure Aspire Service Defaults

Create one `<solution-name>.ServiceDefaults` project using the default Aspire Service Defaults template in Visual Studio. Place it beside the [AppHost](host.md) project in the solution’s `aspire` folder. Keep the generated `Extensions.cs` and package references.

## Reference the shared project

Add a project reference from each API, panel server, daemon and initialization server. Replace `Example` with the solution name and adjust the relative path if needed.

```xml
<ItemGroup>
  <ProjectReference Include="../Example.ServiceDefaults/Example.ServiceDefaults.csproj" />
</ItemGroup>
```

## Register the defaults in Program.cs

Call `AddServiceDefaults()` immediately after creating the host builder. It registers OpenTelemetry, health checks, service discovery and the standard resilience handler for HTTP clients.

For servers that listen for HTTP requests, call `MapDefaultEndpoints()` after building the app and before running it. Keep the server’s existing module registrations and endpoint mappings in place.

```csharp
var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();

// Register the server's modules and services here.

var app = builder.Build();
app.MapDefaultEndpoints();

// Map the server's application endpoints here.

await app.RunAsync();
```

For a KamiSama host that uses `Extend()`, call `AddServiceDefaults()` before `Extend()` and `MapDefaultEndpoints()` after `BuildAsync()`. See the [daemon startup example](../server/daemon-program.md).

The [initialization server](../server/initialization-program.md) calls `AddServiceDefaults()`, runs its initializers and exits. Skip endpoint mapping for this one-time process.

## Verify the generated defaults

Run the AppHost in Development and open a server’s HTTP endpoint. The supplied `Extensions.cs` maps both health routes anonymously in Development only.

| Route | Checks |
| --- | --- |
| `/health` | Readiness across all registered health checks |
| `/alive` | Liveness checks tagged `live`, including the default `self` check |

The generated tracing filter excludes both routes. When `OTEL_EXPORTER_OTLP_ENDPOINT` is set, the host enables the OTLP exporter. Use an application request to check traces in the Aspire dashboard.
