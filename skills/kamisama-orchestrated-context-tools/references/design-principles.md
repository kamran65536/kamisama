# Design Principles

- Use `Globals.cs` only for `global using` directives. Never declare a `Globals` class or a `ServerName` constant in any project.
- No bounded context can communicate to another or even external services.
- All communication is orchestrated by the orchestration layer.
- The orchestration layer is based on the exposed servers. It means all APIs, pages, ... should call only orchestration layer service and then the orchestration layer service will call needed bounded context and external services.
- Use KamiSama NuGet libraries and modules whenever possible. This is a very strict rule.
- Modules, external modules and even exposed servers should follow the KamiSama.Extensions.WebModules structure (which will be explained).
- You can only and only change the files based on the referenced documentation. So if you want to change a file, you should first read the document.

## How Services Are Provided

Client pages/components call client-side service proxies. Proxies call API controllers in `XPanel.Server`. Controllers delegate to services exposed through `XPanel.Abstractions` and implemented in `XPanel.Core`. Orchestration calls BC services through `BoundedContext.Abstractions` and maps all exposed results back to panel-owned contracts.

### Bounded-Context Projects

A BC must not reference another BC's Abstractions project. For a panel, cross-BC coordination must go through `XPanel.Core`. Repository interfaces and implementations remain internal to `BC.Core`; external orchestration uses BC services. BC Core remains unaware of provider implementations.

## Shared service contracts

- Use arrays for collection-valued inputs and DTO properties. Use collection expressions such as `[]` and `[.. values]` where possible. Do not expose `IReadOnlyList<T>` in contracts.
- A service that returns multiple items returns `PagedResult<T>` and takes a dedicated search model. This applies to custom queries such as listing the items in one order, and to external service operations that return multiple items. Define a stable order and bounded page size. Do not return arrays, lists, or any other unpaged collection directly from a service.
- Never use `IAsyncEnumerable<T>` for inputs or outputs. Use a single `Stream` for the bytes of one file input when appropriate. Model one vector as a DTO with an array property. Page operations that produce multiple results.

## Additional boundaries

- `*.Abstractions` contains contracts, DTOs, enums/value types, annotations, and metadata, with almost no behavior. Validation annotations are allowed.
- Cross-BC transactions are discouraged. If one is unavoidable, orchestration owns it.
- Do not resolve significant architectural conflicts by guessing; ask the user.
