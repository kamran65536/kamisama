# Database-backed module

Define `XModule : WebModule` in the owning Core project. Give it a stable `ModuleName` and register its attributed features and repositories with `AutoAddDependenciesFrom<XModule>()`. For modules with settings, also bind the [module options](options.md).

For a database-backed module, accept a database configuration section and an `Action<IMultiProviderDbContextBuilder<XDbContext>>` in Core. Call `AddMultiProviderDbContext<XDbContext>(databaseSection)`, set the module-specific migration history table using `ModuleName`, then invoke the provider callback. Keep existing migration-history table names for deployed modules.

Expose `AddXModule` as an extension on `ExtendedWebApplicationBuilder`. It should pass the configuration sections and provider callback to `AddModule(new XModule(...))`. The [host](../server/apiserver-program.md) supplies the [provider callback](../provider-dbcontext.md).

Replace `Catalog` with the context name.

```csharp
using KamiSama.Extensions.DependencyInjection;
using KamiSama.Modules;
using KamiSama.Repositories.EntityFrameworkCore;
using Example.Catalog.Repositories.Database;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Example.Catalog;

public sealed class CatalogModule(
    IConfigurationSection moduleSection,
    IConfigurationSection databaseSection,
    Action<IMultiProviderDbContextBuilder<CatalogDbContext>> configureProvider) : WebModule
{
    public const string ModuleName = "Catalog";

    public override void ConfigureServices(IServiceCollection services)
    {
        services.AutoAddDependenciesFrom<CatalogModule>();
        services.Configure<CatalogOptions>(moduleSection);
  		services.Configure<DataInitializationOptions>(ModuleName, databaseSection.GetSection("initialization"));

        var dbContextBuilder = services.AddMultiProviderDbContext<CatalogDbContext>(databaseSection)
            .WithMigrationHistoryTable($"{HistoryRepository.DefaultTableName}_{ModuleName}");

        configureProvider(dbContextBuilder);
    }

    public override async Task ApplyConfigurationToAsync(WebApplication app, CancellationToken cancellationToken)
    {
        using var scope = app.Services.CreateScope();

		var initializer = 
			scope.ServiceProvider.GetService<IDatabaseInitializer<CatalogDbContext>>() ??
			new DefaultDatabaseInitializer<CatalogDbContext>(scope.ServiceProvider.GetRequiredService<CatalogDbContext>());

		var options = scope.ServiceProvider.GetRequiredService<IOptionsSnapshot<DataInitializationOptions>>().Get(ModuleName);

		await initializer.InitializeAsync(options, cancellationToken);
    }
}

public static class CatalogModuleExtensions
{
    extension(ExtendedWebApplicationBuilder builder)
    {
        public ExtendedWebApplicationBuilder AddCatalogModule(
            IConfigurationSection moduleSection,
            IConfigurationSection databaseSection,
            Action<IMultiProviderDbContextBuilder<CatalogDbContext>> configureProvider)
            => builder.AddModule(new CatalogModule(databaseSection, configureProvider));
    }
}
```
