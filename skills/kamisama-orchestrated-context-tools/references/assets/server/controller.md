# Resource controller

Use the resource route once on the controller. Adapt the key constraint and inject only the [orchestration interface](features.md) matching each action.

Pass route identifiers and the request to the service. Resolve the caller in the [orchestration service](service.md). Do not extract a caller ID from claims in the controller or pass one as an operation argument.

```csharp
using Example.CatalogApi.Services.Items;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Example.CatalogApi.Controllers;

/// <summary>
/// description
/// </summary>
[ApiController]
[Authorize]
[Route("api/items")]
public sealed class ItemsController : ControllerBase
{
    /// <summary>
    /// description
    /// </summary>
    [HttpPost]
    public Task<ItemDto> AddItem(
        [FromServices] IAddItem service, AddItemRequest request, CancellationToken cancellationToken)
        => service.AddAsync(request, cancellationToken);
    /// <summary>
    /// description
    /// </summary>
    [HttpPut("{itemId:guid}")]
    public Task UpdateItem(
        [FromServices] IUpdateItem service, Guid itemId, UpdateItemRequest request, CancellationToken cancellationToken)
        => service.UpdateAsync(itemId, request, cancellationToken);
    /// <summary>
    /// description
    /// </summary>
    [HttpDelete("{itemId:guid}")]
    public Task DeleteItem([FromServices] IDeleteItem service, Guid itemId, CancellationToken cancellationToken)
        => service.DeleteAsync(itemId, cancellationToken);
    /// <summary>
    /// description
    /// </summary>
    [HttpGet("{itemId:guid}")]
    public Task<ItemDto> FindItem(
        [FromServices] IFindItemById service, Guid itemId, CancellationToken cancellationToken)
        => service.FindByIdAsync(itemId, cancellationToken);
}
```

## Add an API Controller

Put each MVC controller in its own file. Group actions by API resource, with a controller-level route for each resource. Follow the host's route and authorization conventions. When the host uses `api/{resource}`, give `CustomersController` the route `api/customers` and `OrdersController` the route `api/orders`.

Use relative action routes. For example, `[HttpPost]` creates an order at `/api/orders` and `[HttpPost("{orderId:guid}/finalize")]` finalizes that order. Keep order-scoped operations such as line item edits in `OrdersController` when their routes are under `/api/orders/{orderId}`.

Inject the orchestration service interface from `XPanel.Abstractions` and expose that project's request and response types. Return each service call directly with its declared result type, such as `Task<OrderDto>` or `Task`. Leave `IActionResult`, `ActionResult<T>`, result factories, and manual response status or header assignments out of these pass-through actions.

```csharp
/// <summary>
/// description
/// </summary>
[ApiController]
[Authorize]
[Route("api/orders")]
public sealed class OrdersController(IOrdersService orders) : ControllerBase
{
    [HttpGet("{id:guid}")]
    public Task<OrderDto> Find(Guid id, CancellationToken cancellationToken)
        => orders.FindByIdAsync(id, cancellationToken);
}
```

Services signal expected failures with `KamiSama.Chassis.HttpExceptions`, such as `UnAuthorizedException`, `ForbiddenException`, `NotFoundException`, and `NotImplementedHttpException`. Keep authentication and authorization configured in the host. The MVC filter converts exceptions raised by actions and services to ProblemDetails.

In Server, reference `KamiSama.Chassis.ProblemDetails` and register its MVC filter and localization. Use a public `Resources` marker beside `Properties/Resources.resx` in the Server's Abstractions project. Import that marker's namespace in `Program.cs`. Resource names match each exception's localization key, and format placeholders match the exception's localization arguments.

```csharp
using KamiSama.Chassis.ProblemDetails;
using Example.OrdersApi.Properties;

webBuilder.Services.AddLocalization();
webBuilder.Services.AddControllers()
    .AddExceptionFilterForProblemDetails(options => options.UseResourceLocalizer<Resources>());
```

When the host uses the KamiSama localization module, compose `AddLocalizationModule` from its `modules:localization` configuration section for request culture selection.

When adapting generated controllers, check that they follow the same return and error-handling conventions. Verify an action's normal return and a representative localized HTTP exception.
