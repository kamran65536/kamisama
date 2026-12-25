# Entity

Replace `Item` and its properties with the persisted type. `Id` is the primary key by convention.

```csharp
namespace Example.Catalog.Entities;

/// <summary>
/// Item entity description
/// </summary>
public class Item
{
    /// <summary>
    /// uniquie id
    /// </summary>
    public Guid Id { get; set; }
    /// <summary>
    /// property description
    /// </summary>
    [MaxLength(100)]
    public required string Name { get; set; }
    /// <summary>
    /// property description
    /// </summary>
    public required virtual ParentAnotherEntity AnotherEntity { get; set; }
    /// <summary>
    /// property description
    /// </summary>
    public virtual ICollection<ChildOtherEntity> OtherEntities {get; set; } = [];
}
```

## Keys and relationships

Use conventional names such as `Id` for keys and `OrderId` for a foreign key associated with an `Order` navigation. Use nullable reference types to express required and optional relationships. Pair reference and collection navigations for one-to-many relationships and pair collection navigations for many-to-many relationships. Use a single navigation when only one direction is needed. For example, an edited record can reference its preserved original through a nullable `OriginalRecord` navigation. EF Core can infer the shadow `OriginalRecordId` foreign key.

Rely on conventional value generation for generated keys. Use supported mapping attributes such as `[Index]` or `[InverseProperty]` when they express a required index or disambiguate a navigation that EF Core cannot infer. Omit attributes that duplicate a convention.

## Domain selection

Keep filtering, ordering, and other domain selection rules on the entity or aggregate. Use named methods such as `order.GetActiveItemIds()` in DTO mappings. Map the selected values without restating the selection rules in DTOs or controllers.

## Design notes
strings, byte[] and other variable size should be explicitly stated as attributes. if you don't know it, ask beforehand.

owned entities should hold a efcore [Owned] attribute.