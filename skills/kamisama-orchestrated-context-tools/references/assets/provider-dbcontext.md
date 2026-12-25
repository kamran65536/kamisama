# PostgreSQL provider

Put the PostgreSQL context subclass and its `AddPostgresql` extension in the provider project. The provider project references Core and `KamiSama.Repositories.EntityFrameworkCore.Postgresql`.

Use the [Core context](bounded-context/dbcontext.md) as the base class and the provider type as the options argument. Replace `Catalog` consistently in the provider and registration extension.

```csharp
using Example.Catalog.Repositories.Database;
using Microsoft.EntityFrameworkCore;

namespace Example.Catalog.Repositories.Postgresql;

public sealed class PostgresqlCatalogDbContext(
    DbContextOptions<PostgresqlCatalogDbContext> options) : CatalogDbContext(options);
```

Expose the typed extension for [host registration](server/apiserver-program.md#database-configuration).

```csharp
using Example.Catalog.Repositories.Database;
using Example.Catalog.Repositories.Postgresql;
using KamiSama.Repositories.EntityFrameworkCore;
using KamiSama.Repositories.EntityFrameworkCore.Postgresql;

namespace Example.Catalog;

public static class MultiProviderDbContextBuilderExtensions
{
    extension(IMultiProviderDbContextBuilder<CatalogDbContext> builder)
    {
        public IMultiProviderDbContextBuilder<CatalogDbContext> AddPostgresql()
            => builder.AddPostgresql<CatalogDbContext, PostgresqlCatalogDbContext>();
    }
}
```

Configure the provider independently of creating migrations or initializing a database.
