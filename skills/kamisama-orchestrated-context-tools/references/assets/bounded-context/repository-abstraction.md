# Repository interface

Use the entity and key type from the bounded context. Keep the interface and its [implementation](repository-implementation.md) internal to Core.

```csharp
using Example.Catalog.Entities;
using KamiSama.Chassis.Commons.Repositories;
using KamiSama.Extensions.Paging;

namespace Example.Catalog.Repositories.Abstractions;

internal interface IItemRepository :
    IGenericRepository<Item, SearchModel>,
    ILookupByIdRepository<Item, Guid>,
    ILookupByNameRepository<Item>;
```

## Design Note
do not define custom methods as much as possible.
prefer using ILookupById if the entity has an id.
use ILookupByName on demand.