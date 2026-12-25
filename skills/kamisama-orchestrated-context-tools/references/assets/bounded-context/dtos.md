# Bounded context DTOs

In `Dtos.cs`, keep the fields required by each operation. The identifier in this example is part of the response.

```csharp
namespace Example.Catalog.Services.Items;

/// <summary>
/// Item data summary
/// </summary>
public record ItemDto(Guid Id, string Name, int DetailedProperty, SomeEnum Enum);
/// <summary>
/// Item data
/// </summary>
public record ItemListItemDto(Guid Id, string Name, SomeEnum Enum);
/// <summary>
/// Add request summary
/// </summary>
public record AddItemRequest([Required] string Name, [Required] int DetailedProperty, [Required] SomeEnum Enum);
/// <summary>
/// Update reqyest summary
/// </summary>
public record UpdateItemRequest([Required] string Name, [Required] int DetailedProperty, [Required] SomeEnum Enum);

public record ItemSearchModel(int Page, int PageSize, string? Name, SomeEnum[]? Enums, string? Order = null) : SearchModel(Page, PageSize, Order)
{
      public new ItemSearchModel All { get; } = new (default, default, default, default);
}
```

Follow the [shared service contracts](../../design-principles.md#shared-service-contracts) for collection properties, paging and file inputs.
search models should follow the KamiSama.Extensions.Core.Paging.SearchModel. kamisama library will handle page and pagesize and order default values.
validation attributes exist in the form annotations if needed.
note that enum values are sent as array.
all records should have summary.
records should not have properties inside and should have record fields as much as possible.
list item dtos are not necessarily the same as item dtos.
