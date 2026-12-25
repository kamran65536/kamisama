# Orchestration lookup

Implement one [orchestration operation](features.md) per service. Resolve the authenticated user inside the orchestration service through `KamiSama.Modules.Identity.Services.Users.IFindCurrentUser.GetCurrentUserAsync(cancellationToken)`.

Replace the `Bc` alias with the bounded context contract namespace. Map the returned DTO to the [server DTO](dtos.md). The cast assumes both enums use the same numeric values. Otherwise, map each value explicitly.

```csharp
using KamiSama.Extensions.DependencyInjection;
using KamiSama.Modules.Identity.Services.Users;
using Bc = Example.Catalog.Services.Items;

namespace Example.CatalogApi.Services.Items;

[AutoInjectScoped<IFindItemById>]
internal sealed class FindItemById(IFindCurrentUser findCurrentUser, Bc.IFindItemById feature)
    : IFindItemById
{
    public async Task<ItemDto> FindByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var currentUser = await findCurrentUser.GetCurrentUserAsync(cancellationToken);

        var item = await feature.FindByIdAsync(id, cancellationToken);
        return new ItemDto(item.Id, item.Name, item.DetailedProperty, (SomeEnum)item.Enum);
    }
}
```

