# Page header component

Save as `PageHeader.razor`. Supply a title and BlazorBootstrap icon at the call site.

```razor
<h1 class="mb-4 d-flex align-items-center gap-2">
    <Icon Name="@Icon" />
    <span>@Title</span>
</h1>

@code {
    [Parameter]
    public string Title { get; set; } = string.Empty;

    [Parameter]
    public IconName Icon { get; set; }
}
```
