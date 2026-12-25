# Orchestration DTOs

Define these records in the server’s Abstractions project in `Services/Items/Dtos.cs`. Follow the [bounded context DTOs](../bounded-context/dtos.md) and map the types in the [orchestration service](service.md). Replace `SomeEnum` with the server’s own enum.

```csharp
using System.ComponentModel.DataAnnotations;
using KamiSama.Extensions.Paging;

namespace Example.CatalogApi.Services.Items;

/// <summary>Returns the details of one item.</summary>
public record ItemDto(Guid Id, string Name, int DetailedProperty, SomeEnum Enum);

/// <summary>Returns the fields displayed in an item list.</summary>
public record ItemListItemDto(Guid Id, string Name, SomeEnum Enum);

/// <summary>Supplies the fields required to create an item.</summary>
public record AddItemRequest(
    [Required] string Name,
    [Required] int DetailedProperty,
    [Required] SomeEnum Enum);

/// <summary>Supplies replacement values for an existing item.</summary>
public record UpdateItemRequest(
    [Required] string Name,
    [Required] int DetailedProperty,
    [Required] SomeEnum Enum);

/// <summary>Filters items by name and enum values and specifies paging and ordering.</summary>
public record ItemSearchModel(
    int Page,
    int PageSize,
    string? Name,
    SomeEnum[]? Enums,
    string? Order = null) : SearchModel(Page, PageSize, Order)
{
    /// <summary>Requests all items without filters.</summary>
    public new static ItemSearchModel All { get; } = new(0, 0, null, null);
}
```

- Give every record an XML summary. Prefer positional fields and apply validation annotations where required.
- Include only the fields each operation needs. Here, the list omits `DetailedProperty`.
- Pass page, page size and order to KamiSama’s `SearchModel`. Send enum filters as an array, even for one selected value.

Follow the [shared service contracts](../../design-principles.md#shared-service-contracts) for collection properties, paging and file inputs.
