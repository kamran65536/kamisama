# Bounded context features

In `Features.cs`, replace `Item` with the resource and `Guid` with its key type. The request and response types belong to this context’s [DTOs](dtos.md).

```csharp
using KamiSama.Chassis.Commons.Features;

namespace Example.Catalog.Services.Items;
/// <summary>
/// feature description
/// </summary>
public interface IAddItem : IAddFeature<AddItemRequest, ItemDto>;
/// <summary>
/// feature description
/// </summary>
public interface IUpdateItem : IUpdateFeature<UpdateItemRequest, Guid>;
/// <summary>
/// feature description
/// </summary>
public interface IDeleteItem : IDeleteFeature<Guid>;
/// <summary>
/// feature description
/// </summary>
public interface IFindItemById : IFindByIdFeature<ItemDto, Guid>;
/// <summary>
/// feature description
/// </summary>
public interface IFindItemByName : IFindByNameFeature<ItemDto>;
```

For operations returning multiple items, follow the [shared service contracts](../../design-principles.md#shared-service-contracts).

Give a modification the standard update contract when it changes an existing resource. Use `IUpdateFeature<TRequest, TKey>.UpdateAsync(key, request, cancellationToken)` where available. See the [standalone feature bases](service.md#crud-feature-bases).
