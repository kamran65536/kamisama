# Panel startup

Each panel owns its runtime module registration in `XPanel.Server`. Run one-time database initialization in the [initialization server](initialization-program.md).

These excerpts cover component registration and endpoint mapping. Use the panel’s existing authentication, authorization policy, localization, controller and bounded context registrations.

```csharp
var webBuilder = WebApplication.CreateBuilder(args);
webBuilder.AddServiceDefaults();
var components = webBuilder.Services
    .AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddAuthenticationStateSerialization();
components.AddInteractiveWebAssemblyComponents();
webBuilder.Services.AddCascadingAuthenticationState();
webBuilder.Services.AddBlazorBootstrap();

var builder = webBuilder
    .Extend()
    .AddModule<ManagementPanelModule>();
```

After configuring the host modules and middleware, map the panel components. Replace the client marker and policy name with those registered by the host.

```csharp
var app = await builder.BuildAsync(CancellationToken.None);
app.MapDefaultEndpoints();
app.MapStaticAssets().AllowAnonymous();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(Example.ManagementPanel.ClientAssemblyMarker).Assembly)
    .RequireAuthorization("Administrator");

await app.RunAsync();
```
