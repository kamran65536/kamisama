# External service contract

Replace `Conversion` with the service name. The operation takes a single input and returns a page of results. See the [request, result and search types](dtos.md).

```csharp
using KamiSama.Extensions.Paging;

namespace Example.Externals.Conversion.Services;

public interface IConvertFile
{
    Task<PagedResult<ConvertedFile>> ConvertAsync(
        FileInput input, ConvertedFileSearchModel searchModel, CancellationToken cancellationToken);
}
```

For operations returning multiple items, follow the [shared service contracts](../../design-principles.md#shared-service-contracts).
