# WebAssembly client services

Implement each [server operation](features.md) in a separate client service. Inject `IRestBuilder`, use the server’s [request and response types](dtos.md), and pass the caller’s cancellation token to the HTTP method.

## POST an item

This example calls `POST api/items` on the [items controller](controller.md). Replace `ServiceRoutes.ApiBase` with the absolute service URL for your environment. Set `ServiceRoutes.Items` to the relative path `api/items`.

```csharp
using Example.CatalogApi.Services.Items;
using KamiSama.Extensions.DependencyInjection;
using KamiSama.Extensions.RestSharp;

namespace Example.ManagementPanel.Services.Items;

[AutoInjectScoped<IAddItem>]
internal sealed class AddItemClient(IRestBuilder restBuilder) : IAddItem
{
    public Task<ItemDto> AddAsync(AddItemRequest request, CancellationToken cancellationToken)
        => restBuilder
            .ForServiceUrl(ServiceRoutes.ApiBase, ServiceRoutes.Items)
            .WithBody(request, "application/json")
            .PostAsync<ItemDto>(cancellationToken);
}
```

## GET, PUT and DELETE by ID

Use the same imports and namespace in each service file. Set `ServiceRoutes.ItemById` to `api/items/{itemId}`. The name passed to `AddUrlSegment` must match the placeholder. Start each request with `ForServiceUrl` because it replaces the previous request on the builder.

```csharp
[AutoInjectScoped<IFindItemById>]
internal sealed class FindItemByIdClient(IRestBuilder restBuilder) : IFindItemById
{
    public Task<ItemDto> FindByIdAsync(Guid id, CancellationToken cancellationToken)
        => restBuilder
            .ForServiceUrl(ServiceRoutes.ApiBase, ServiceRoutes.ItemById)
            .AddUrlSegment("itemId", id)
            .GetAsync<ItemDto>(cancellationToken);
}
```

The update and delete actions return `Task`, so the client skips response deserialization.

```csharp
[AutoInjectScoped<IUpdateItem>]
internal sealed class UpdateItemClient(IRestBuilder restBuilder) : IUpdateItem
{
    public Task UpdateAsync(Guid id, UpdateItemRequest request, CancellationToken cancellationToken)
        => restBuilder
            .ForServiceUrl(ServiceRoutes.ApiBase, ServiceRoutes.ItemById)
            .AddUrlSegment("itemId", id)
            .WithBody(request, "application/json")
            .PutAsyncWithoutResponse(cancellationToken);
}
```

```csharp
[AutoInjectScoped<IDeleteItem>]
internal sealed class DeleteItemClient(IRestBuilder restBuilder) : IDeleteItem
{
    public Task DeleteAsync(Guid id, CancellationToken cancellationToken)
        => restBuilder
            .ForServiceUrl(ServiceRoutes.ApiBase, ServiceRoutes.ItemById)
            .AddUrlSegment("itemId", id)
            .DeleteAsync(cancellationToken);
}
```

## Client registration

Register RestSharp and discover attributed services in the client assembly.

```csharp
using KamiSama.Extensions.DependencyInjection;
using KamiSama.Extensions.RestSharp;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
```

Inside the client entry point, register the services before building the host.

```csharp
var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.Services.AddKamiSamaRestSharp();
builder.Services.AutoAddDependenciesFrom<Program>();
```
