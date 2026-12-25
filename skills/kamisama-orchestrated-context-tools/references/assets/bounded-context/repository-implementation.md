# Repository implementation

Use the provider-neutral context and the [internal repository interface](repository-abstraction.md). Use the KamiSama generic repository for common operations and query named `DbSet` properties from custom repositories. Adjust the ordering to match the query.

```csharp
using Example.Catalog.Entities;
using Example.Catalog.Repositories.Abstractions;
using Example.Catalog.Repositories.Database;
using KamiSama.Chassis.Commons.Repositories;
using KamiSama.Extensions.DependencyInjection;
using KamiSama.Extensions.Paging;

namespace Example.Catalog.Repositories.Implementations;

[AutoInjectScoped<IItemRepository>]
internal sealed class ItemRepository(CatalogDbContext context)
    : GenericRepository<Item, ItemSearchModel, CatalogDbContext>(context), IItemRepository
{
    public Task<Item?> FindByIdAsync(Guid id, CancellationToken cancellationToken)
        => FindAsync(item => item.Id == id, cancellationToken);

    public Task<bool> ExistsByIdAsync(Guid id, CancellationToken cancellationToken)
        => AnyAsync(item => item.Id == id, cancellationToken);

    protected override IQueryable<Item> ApplySearchModel(IQueryable<Item> query, ItemSearchModel searchModel)
    {
        if (searchModel.Name != null) // string search mode
           query = query.Where(x => x.Name.ToLower() == searchModel.Name.ToLower());
        if (searchModel.Enums != null) // enum search mode
           query = query.Where(x => searchModel.Enums.Contains(x.Enum));
        if (searchModel.ParentName != null) // parent search mode
           query = query.Where(x => x.Parent.Name.ToLower() == searchModel.ParentName.ToLower());
        if (searchModel.Text != null) // complex search mode
        {
           var text = searchModel.Text.ToLower(); // prepare the data beforehand

           query = query.Where(x => (x.Name.ToLower() == text) || (x.Parent.Name.ToLower() == text));
        }

        return (searchModel.OrderBy ?? "id").ToLower() switch
        {
            "id" => query.OrderBy(x => x.Id),
            "+id" => query.OrderBy(x => x.Id),
            "-id" => query.OrderByDescending(x => x.Id),
            "name" => query.OrderBy(x => x.Name.ToLower()),
            "+name" => query.OrderBy(x => x.Name.ToLower()),
            "-name" => query.OrderByDescending(x => x.Name.ToLower()),
        };
    }
}
```

## Lookups and lazy loading

Use the generic repository's lookup for find-by-ID. When the configured EF Core provider enables lazy-loading proxies, keep the navigations virtual and rely on them. Do not add `Include`, `ThenInclude`, or split queries to the standard lookup. Verify access while the scoped context is alive.

## Concurrency

Keep concurrency policy explicit. Do not introduce revision properties or catch `DbUpdateConcurrencyException` unless the project explicitly requires that design.
