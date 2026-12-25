# KamiSama Programming Style
The KamiSama programming style is a .NET solution structure and best practices in code using KamiSama NuGet libraries.

## Solution Architecture
The solution contains these grand parts:

- modules: the bounded context based on KamiSama modular design
- externals: the external services package used in the system (like SMS, email, ...)
- servers: the exposed API, panels, daemons and initialization
- Aspire: [AppHost](./assets/aspire/host.md) and [Service Defaults](./assets/aspire/service-defaults.md) projects
- tests: the test project
- solution global files like props.xml, migrate.ps1, build-and-push.ps1 ...

Inside the `.slnx` file, there should be these solution folders (not real ones). See `./assets/slnx.md` for structure.

This document will explain the KamiSama style solution structure.

See [Design Principles](design-principles.md).

## Bounded Context Modules

The file structure is:

```text
<solution-name>.<bc-name>.Abstractions/
  <solution-name>.<bc-name>.Abstractions.csproj                                 Uses shared project configurations. See ./assets/props.md. Namespace is <solution-name>.<bc-name>
  DataTypes/                                                                    BC enums and value types
  Services/<service-category>/
    Features.cs                                                                 BC service interfaces. See ./assets/bounded-context/features.md
    Dtos.cs                                                                     DTOs used by those interfaces. See ./assets/bounded-context/dtos.md
  Globals.cs                                                                    Reusable global usings. See ./assets/bounded-context/abstractions-globals.md
<solution-name>.<bc-name>.Core/
  <bc-name>.Core.csproj                                                         Uses shared project configurations. See ./assets/props.md. Namespace is <solution-name>.<bc-name>
  Entities/                                                                     BC entities. See ./assets/bounded-context/entity.md
  Services/<service-category>/                                                  BC service implementations
  Services/<service-category>/<service-name>.cs                                 Per service implementation file. See ./assets/bounded-context/service.md
  Repositories/
    Abstractions/                                                               Repository interfaces. See ./assets/bounded-context/repository-abstraction.md
    Configuration/                                                              EF Core configurations, when needed. See ./assets/bounded-context/efcore-configuration.md
    Implementations/                                                            Repository implementations. See ./assets/bounded-context/repository-implementation.md
    Database/<bc-name>DbContext.cs                                              Provider-neutral context. See ./assets/bounded-context/dbcontext.md
  <bc-name>Module.cs                                                            KamiSama WebModule and builder extension. See ./assets/bounded-context/webmodule.md
  <bc-name>Options.cs                                                           Options from IConfigurationSection. See ./assets/bounded-context/options.md
  Globals.cs                                                                    Reusable global usings. See ./assets/bounded-context/core-globals.md
<solution-name>.<bc-name>.<database-provider>
  <bc-name>.Core.csproj                                                         Uses shared project configurations. See ./assets/props.md. Namespace is <solution-name>.<bc-name>
  Repositories/<database-provider>/<database-provider><bc-name>DbContext.cs     See ./assets/provider-dbcontext.md
  Repositories/<database-provider>/migrations                                   EF Core migrations go here.
```

## External Services
The file structure is:

```text
<solution-name>.Externals.<service-name>.Abstractions/
  <solution-name>.Externals.<service-name>.Abstractions.csproj                  Uses shared project configurations. See ./assets/props.md. Namespace is <solution-name>.Externals.<service-name>
  Services/
     Features.cs                                                                External service interfaces. See ./assets/externals/features.md
     Dtos.cs                                                                    External services DTOs. See ./assets/externals/dtos.md
  Globals.cs                                                                    Reusable global usings. See ./assets/externals/abstractions-globals.md
<solution-name>.Externals.<service-name>.Core/                                  Mock and service broker implementation
  <solution-name>.Externals.<service-name>.Core.csproj                          Uses shared project configurations. See ./assets/props.md. Namespace is <solution-name>.Externals.<service-name>
  Services/
     Server1Broker.cs                                                           Default implementation (service broker) for service1. See ./assets/externals/service-broker.md
     MockService1.cs                                                            Mocked service1 for testing and ...
  <service-name>ServicesModule.cs                                               KamiSama WebModule and builder extension. See ./assets/externals/webmodule.md
  <service-name>Options.cs                                                      Configuration options for the service. At least it has the default service name. See ./assets/externals/options.md
```

## Servers
There are different types of servers:
- API server
- panels
- daemon server
- initialization server

All these types of servers should follow the orchestration layer design.
This means requests hit the orchestration layer implementation, then, based on need, the request will be passed between different bounded contexts and modules. No module can communicate to another directly.

### Shared Server Orchestration Layer

The file structure is:

```text
<solution-name>.<server-name>.Abstractions/                                     Orchestration services abstraction layer
  <solution-name>.<server-name>.Abstractions.csproj                             Uses shared project configurations. See ./assets/props.md. Namespace is <solution-name>.<server-name>
  Properties/
      Resources.resx                                                            Neutral localization for the orchestration layer
      Resources.resx.cs                                                         Generated code by tool. Should not be changed directly.
      Resources.<lang>.resx                                                     Language-specific localization. Like en-US
  DataTypes/                                                                    Value types and enums
  Services/<service-category>/
      Features.cs                                                               Server interfaces. See ./assets/server/features.md
      Dtos.cs                                                                   Server interfaces. See ./assets/server/dtos.md
  Globals.cs                                                                    Reusable global usings. See ./assets/server/abstractions-globals.md
<solution-name>.<server-name>.Core/                                             Orchestration services implementation layer
  <solution-name>.<server-name>.Core.csproj                                     Uses shared project configurations. See ./assets/props.md. Namespace is <solution-name>.<server-name>
  Services/<service-category>/
  Services/<service-category>/<service-name>.cs                                 Per service implementation file. See ./assets/server/service.md
  <server-name>Module.cs                                                        KamiSama WebModule and builder extension. See ./assets/server/webmodule.md
  <server-name>Options.cs                                                       Options from IConfigurationSection. See ./assets/server/options.md
  Globals.cs                                                                    Reusable global usings. See ./assets/server/core-globals.md
```

### API Server

API includes the orchestration layer plus the following file structure:

```text
<solution-name>.<server-name>.Server/
  <solution-name>.<server-name>.Server.csproj                                   Uses shared project configurations. See ./assets/props.md. Namespace is <solution-name>.<server-name>
  Controllers/
     ApiController1.cs                                                          An API controller. See ./assets/server/controller.md
  Globals.cs                                                                    Reusable global usings. See ./assets/server/apiserver-globals.md
  Program.cs                                                                    ASP.NET Core initialization for the server. See ./assets/server/apiserver-program.md
  Dockerfile                                                                    See ./assets/server/Dockerfile.md
  appsettings.json                                                              App settings (usually minimal, no configuration goes here)
  appsettings.Development.json                                                  Development configuration (database, configs, ...)
```

### Panels

`server-name` are usually like UserPanel, AdminPanel, ...
Panel includes the orchestration layer plus the following file structure:

```text
<solution-name>.<server-name>.Client/
  <solution-name>.<server-name>.Client.csproj                                   Uses shared project configurations. See ./assets/props.md. Namespace is <solution-name>.<server-name>
  _Imports.razor                                                                See ./assets/server/panel-client-imports.md
  Routes.razor                                                                  Blazor route. See ./assets/server/routes.md
  Components/                                                                   Components used by client and server. See ./assets/server/panel-component.md
    RedirectToLogin.razor                                                       See ./assets/server/panel-redirect-to-login.md
  Layout/
    MainLayout.razor
  Pages/
    <page-category>/
       Page1.razor                                                              Some page (can be client or server side). See ./assets/server/page.md
    Home.razor                                                                  Home page. See ./assets/server/page.md
  Services/
    <service-category>/
       Service1.cs                                                              REST API call for server's API controllers for WebAssembly mode using KamiSama.Extensions.RestSharp. See ./assets/server/client-service.md
  Utilities/
    SafeRunner.cs                                                               Safely running a code. See ./assets/server/saferunner.md
<solution-name>.<server-name>.Server/
  <solution-name>.<server-name>.Server.csproj                                   Uses shared project configurations. See ./assets/props.md. Namespace is <solution-name>.<server-name>
  wwwroot/                                                                      Contents. Like CSS, JS, fonts and images.
  Components/
     _Imports.razor                                                             See ./assets/server/panel-server-imports.md
     Pages/
        Account/                                                                Account management which should be server-side rendered. See ./assets/server/panel-adminpages.md
            AccessDenied.razor
            ChangePassword.razor
            Login.razor
            Logout.razor
     App.razor                                                                  Blazor App. See ./assets/server/panel-server-app.md
  Controllers/
     ApiController1.cs                                                          An API controller. See ./assets/server/controller.md
  Globals.cs                                                                    Reusable global usings. See ./assets/server/apiserver-globals.md
  Program.cs                                                                    ASP.NET Core initialization for the server. See ./assets/server/panel-program.md
  Dockerfile                                                                    See ./assets/server/Dockerfile.md
  appsettings.json                                                              App settings (usually minimal, no configuration goes here)
  appsettings.Development.json                                                  Development configuration (database, configs, ...)
```

### Daemon
Panel includes the orchestration layer plus the following file structure:

```text
<solution-name>.<server-name>.Server/
  <solution-name>.<server-name>.Server.csproj                                   Uses shared project configurations. See ./assets/props.md. Namespace is <solution-name>.<server-name>
  HostedServices/
     SomeBackgroundService.cs                                                   See ./assets/server/hostedservice.md
  Globals.cs                                                                    Reusable global usings. See ./assets/server/daemon-globals.md
  Program.cs                                                                    ASP.NET Core initialization for the server. See ./assets/server/daemon-program.md
  Dockerfile                                                                    See ./assets/server/Dockerfile.md
  DaemonOptions.cs                                                              See ./assets/server/options.md
  appsettings.json                                                              App settings (usually minimal, no configuration goes here)
  appsettings.Development.json                                                  Development configuration (database, configs, ...)
```

### Initialization

```text
<solution-name>.<server-name>.Server/
  <solution-name>.<server-name>.Server.csproj                                   Uses shared project configurations. See ./assets/props.md. Namespace is <solution-name>.<server-name>
  Initializers/
    <bc1-name>Initializer.cs                                                    Bounded context 1 initializer. See ./assets/server/initializers.md
  Assets/                                                                       Images, contents, ... used by initializers.
  Globals.cs                                                                    Reusable global usings. See ./assets/server/initialization-globals.md
  Program.cs                                                                    ASP.NET Core initialization for the server. See ./assets/server/initialization-program.md
  Dockerfile                                                                    See ./assets/server/Dockerfile.md
  appsettings.json                                                              App settings (usually minimal, no configuration goes here)
  appsettings.Development.json                                                  Development configuration (database, configs, ...)
```

## Tests
All tests go into one project: `<solution-name>.Tests`.

## Global Files

Global files are:
    - props.xml                                                                 shared project configurations. See `./assets/props.md`.
    - migrate.ps1                                                               used for database migrations. See `./assets/migrate.md`.
    - build-and-push.ps1                                                        used for Docker image build and push into registry. See `./assets/build-and-push.md`.
