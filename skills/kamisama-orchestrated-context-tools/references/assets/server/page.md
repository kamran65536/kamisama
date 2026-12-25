# Panel home page

Replace the route and resource key for each page. `T` comes from the [client imports](panel-client-imports.md).

```razor
@page "/"

<PageTitle>@T["Home"]</PageTitle>

<div class="page-heading">
    <h1 class="h3 mb-2">@T["Home"]</h1>
</div>
```
