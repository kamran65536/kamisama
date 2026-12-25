# Orchestration features

Give each orchestration operation its own interface in Abstractions and [implementation in Core](service.md). Each has one service method. Use server-owned [request and response types](dtos.md) in `Features.cs`. Replace `Item` and `Guid` with the resource and key type.

Give a modification the standard update contract when it changes an existing resource. Use `IUpdateFeature<TRequest, TKey>.UpdateAsync(key, request, cancellationToken)` where available.

```csharp
using KamiSama.Chassis.Commons.Features;

namespace Example.CatalogApi.Services.Items;

/// <summary>
/// Creates an item and returns its details.
/// </summary>
public interface IAddItem : IAddFeature<AddItemRequest, ItemDto>;

/// <summary>
/// Updates the item identified by its key.
/// </summary>
public interface IUpdateItem : IUpdateFeature<UpdateItemRequest, Guid>;

/// <summary>
/// Deletes the item identified by its key.
/// </summary>
public interface IDeleteItem : IDeleteFeature<Guid>;

/// <summary>
/// Finds an item by its identifier.
/// </summary>
public interface IFindItemById : IFindByIdFeature<ItemDto, Guid>;

/// <summary>
/// Finds an item by name.
/// </summary>
public interface IFindItemByName : IFindByNameFeature<ItemDto>;
```

For operations returning multiple items, follow the [shared service contracts](../../design-principles.md#shared-service-contracts).
