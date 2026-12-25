# Client imports

Replace the namespace and role with the panel’s own values. The `T` localizer uses the server contract assembly’s `Resources` type.

```razor
@using System.Net.Http
@using System.Net.Http.Json
@using BlazorBootstrap
@using Microsoft.AspNetCore.Authorization
@using Microsoft.AspNetCore.Components.Authorization
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Routing
@using Microsoft.AspNetCore.Components.Web
@using static Microsoft.AspNetCore.Components.Web.RenderMode
@using Microsoft.AspNetCore.Components.Web.Virtualization
@using Microsoft.JSInterop
@using Example.ManagementPanel
@using Example.ManagementPanel.Components
@using Microsoft.Extensions.Logging
@using Example.ManagementPanel.DataTypes
@using Example.ManagementPanel.Utilities

@attribute [Authorize(Roles = "Administrator")]

@using Example.ManagementPanel.Properties
@inject Microsoft.Extensions.Localization.IStringLocalizer<Resources> T
```
