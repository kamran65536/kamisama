# Redirect to sign-in

Set the account route to the panel’s sign-in endpoint. The component encodes the current address in `returnUrl` and requests a full navigation.

```razor
@namespace Example.ManagementPanel
@inject NavigationManager NavigationManager

@code {
    protected override void OnInitialized()
        => NavigationManager.NavigateTo(
            $"Account/Login?returnUrl={Uri.EscapeDataString(NavigationManager.Uri)}",
            forceLoad: true);
}
```
