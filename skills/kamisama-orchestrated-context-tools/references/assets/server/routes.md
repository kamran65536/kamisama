# Panel routes

Use the assembly containing the routable components and the panel’s default layout. The [login redirect](panel-redirect-to-login.md) handles unauthorized navigation.

```razor
@namespace Example.ManagementPanel

<Router AppAssembly="typeof(Program).Assembly">
    <Found Context="routeData">
        <AuthorizeRouteView RouteData="routeData" DefaultLayout="typeof(Layout.MainLayout)">
            <NotAuthorized>
                <RedirectToLogin />
            </NotAuthorized>
        </AuthorizeRouteView>
    </Found>
    <NotFound>
        <LayoutView Layout="typeof(Layout.MainLayout)">
            <h1>@T["The requested item was not found."]</h1>
        </LayoutView>
    </NotFound>
</Router>
```
