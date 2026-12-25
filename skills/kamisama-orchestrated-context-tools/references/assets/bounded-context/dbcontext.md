# Provider-neutral DbContext

Keep the context provider-neutral in Core and expose a named `DbSet<TEntity>` for each persisted entity. Choose a set name that works as the table name by convention. Keep provider registration in the [provider project](../provider-dbcontext.md) and compose it in [Server](../server/apiserver-program.md).

This excerpt shows how Core discovers [entity configurations](efcore-configuration.md). Substitute the context type from the assembly that contains the mappings.

```csharp
using Microsoft.EntityFrameworkCore;

namespace Example.Catalog.Repositories.Database;

public class CatalogDbContext(DbContextOptions options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CatalogDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
```

Use the named sets for [custom repository queries](repository-implementation.md). See [entity design](entity.md) for keys and relationships.
add ApplyConfigurationsFromAssembly if any IEntityTypeConfiguration exists.