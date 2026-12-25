# Find an item by ID

Use the operation’s interface, entity, DTO, repository and key type. The base feature handles the lookup.

```csharp
using Example.Catalog.Entities;
using Example.Catalog.Repositories.Abstractions;
using KamiSama.Chassis.Commons.Features;
using KamiSama.Extensions.DependencyInjection;

namespace Example.Catalog.Services.Items;

[AutoInjectScoped<IFindItemById>]
internal sealed class FindItemById(IItemRepository repository)
    : GenericFindByIdFeature<Item, ItemDto, IItemRepository, Guid>(repository), IFindItemById
{
    protected override Task<ItemDto> ConvertToDto(Item entity, CancellationToken cancellationToken)
        => Task.FromResult(entity.ToDto());
}
```

The mapping helper projects the fields exposed by the DTO. Keep [domain selection rules](entity.md#domain-selection) on the entity or aggregate.

```csharp
internal static class ItemMappings
{
    internal static ItemDto ToDto(this Item item)
        => new(item.Id, item.Name);
}
```

## CRUD feature bases

Derive add, update, delete, find-by-ID, and list features separately from the corresponding standalone KamiSama bases. For example, use `GenericAddFeature`, `GenericUpdateFeature`, `GenericDeleteFeature`, `GenericFindByIdFeature`, and `GenericListFeature` where those are the names in the installed version. Do not use `FeatureDefinitionBase` or its nested bases. Review template output for this pattern before accepting it.
