# External service DTOs

Set the input and result fields to match the service contract. The search model carries the page number and page size.

```csharp
using KamiSama.Extensions.Paging;

namespace Example.Externals.Conversion.Services;

public sealed record FileInput(string MediaType, Stream Content);
public sealed record ConvertedFile(string MediaType, Stream Content);
public sealed record ConvertedFileSearchModel(int Page, int PageSize)
    : SearchModel(Page, PageSize);
```

Follow the [shared service contracts](../../design-principles.md#shared-service-contracts) for collection properties, paging and file inputs.
