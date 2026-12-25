# API startup

Use your host’s module sections, identity settings, provider and `Resources` type. `Catalog` is the [bounded context](../bounded-context/webmodule.md) and `CatalogApi` is the [orchestration module](webmodule.md).

```csharp
using KamiSama.Chassis.ProblemDetails;
using KamiSama.Modules;
using KamiSama.Modules.Identity;
using KamiSama.Modules.Localization;
using KamiSama.Repositories.Initialization;
using Example.Catalog;
using Example.CatalogApi;
using Example.CatalogApi.Properties;

var web = WebApplication.CreateBuilder(args);
var database = web.Configuration.GetSection("database");
var modules = web.Configuration.GetSection("modules");
var identity = modules.GetSection("identity");
var jwtKey = identity["jwt:Key"];

if (string.IsNullOrWhiteSpace(jwtKey) || System.Text.Encoding.UTF8.GetByteCount(jwtKey) < 32)
    throw new InvalidOperationException("Set modules__identity__jwt__Key to a signing key of at least 32 bytes.");

web.Services.AddLocalization();
web.Services.AddHttpContextAccessor();
web.Services.AddControllers()
    .AddExceptionFilterForProblemDetails(options => options.UseResourceLocalizer<Resources>());
web.Services.AddAuthorization();
web.Services.PostConfigureAll<DataInitializationOptions>(options =>
{
    options.Migrate = false;
    options.InitializeData = false;
    options.InitializeTestData = false;
});

var builder = web.Extend()
    .AddKamiSamaIdentityModule(identity, database, configureDbContext: provider => provider.AddPostgresql())
    .AddCatalogModule(database, provider => provider.AddPostgresql())
    .AddCatalogApiModule()
    .AddLocalizationModule(modules.GetSection("localization"));

var app = await builder.BuildAsync(CancellationToken.None);
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
await app.RunAsync();
```

## Database configuration

Server references the [selected provider](../provider-dbcontext.md) and passes its extension to the bounded context module during composition. In this example, `AddCatalogModule` receives the database section and `provider => provider.AddPostgresql()`.

In Development appsettings set `database:provider` to `postgresql` and supply `database:connection-string` through the host's secret configuration. Verify that the host resolves the provider-specific context through the provider-neutral context registration.
