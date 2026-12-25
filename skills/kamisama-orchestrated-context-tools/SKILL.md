---
name: kamisama-orchestrated-context-tools
description: Plan or implement authorized KamiSama architecture and integration, including Aspire AppHost and Service Defaults, API controllers, bounded-context modules, and database provider registration.
---

# KamiSama Orchestrated Context Tools

Never use KamiSama templates. Do not install, inspect, recommend, preview or run them. Implement changes directly from the project and the references below.

## Required References

Before answering a KamiSama architecture or integration request, read:

- [references/structure.md](references/structure.md) for the solution layout and the sample paths for each file. Read the relevant sample before editing.
- [Design Principles](references/design-principles.md) for service flow, bounded-context boundaries and [shared service contracts](references/design-principles.md#shared-service-contracts).
- For operation-specific contracts, see [bounded contexts](references/assets/bounded-context/features.md), [orchestration](references/assets/server/features.md) or [external services](references/assets/externals/features.md).
- For Aspire integration, read both [AppHost](references/assets/aspire/host.md) and [Service Defaults](references/assets/aspire/service-defaults.md). Follow the existing solution layout and host configuration.

## Default Behavior

Start with the checked-in projects, contracts and registration code. Follow the documented dependencies and use PascalCase for C# names. Ask only about missing requirements or significant decisions.

For planning requests, describe the changes and stop. For explicit implementation requests, edit the projects directly and verify the result. Preserve the requested scope.

## Integration Requests

- **API controllers.** Put a separate controller for each API resource in Server. Give each controller its resource route prefix and keep action routes relative to it. See [Add an API Controller](references/assets/server/controller.md#add-an-api-controller). Each action delegates directly to its orchestration service. Return the service value or task. Register the KamiSama Chassis ProblemDetails filter with `UseResourceLocalizer<Resources>()` and use the Server's Abstractions project for `Properties/Resources.resx`.
- **Service and feature contracts.** Give each orchestration interface and implementation one operation. Resolve the current user inside orchestration with KamiSama Identity. Derive each CRUD feature from its standalone KamiSama base. Use arrays for inputs and DTO properties, and a dedicated search model with `PagedResult<T>` for results that contain multiple items. Never use `IAsyncEnumerable<T>`.
- **New module.** Define a named `WebModule` and an `AddXModule` extension for `ExtendedWebApplicationBuilder`. Bind typed options from the module's configuration section when the module has settings.
- **Database configuration.** Keep the context registration provider-neutral in Core. Implement the provider extension in the provider project and pass it to the module from Server. Read the [module](references/assets/bounded-context/webmodule.md), [provider](references/assets/provider-dbcontext.md) and [host registration](references/assets/server/apiserver-program.md#database-configuration) examples before editing.

## EF Core Persistence Design

- **DbContext.** Keep it provider-neutral in Core. Expose a named `DbSet<TEntity>` for each persisted entity in the bounded context. Let EF Core use the set name for the table by convention.
- **Repositories.** Keep interfaces and implementations internal to Core. Use the KamiSama generic repository for common operations and access named `DbSet` properties for custom queries.
- **Entities.** Start with conventional key and foreign-key names, nullable reference types, and a single navigation when only one direction is needed. Add an inverse navigation when the model needs it. Keep navigations virtual when using lazy-loading proxies. Let EF Core infer generated keys, relationships, and names. Use supported mapping attributes only to express a requirement the conventions cannot infer.
- **Configuration.** Use a dedicated `IEntityTypeConfiguration<TEntity>` under `Repositories/Configuration` only when conventions and mapping attributes cannot express a required rule. In `OnModelCreating`, use `ApplyConfigurationsFromAssembly(typeof(BoundedContextDbContext).Assembly)` to register configuration classes. Put the mapping rules in those classes.

See [DbContext](references/assets/bounded-context/dbcontext.md), [repositories](references/assets/bounded-context/repository-implementation.md), [entities](references/assets/bounded-context/entity.md) and [EF Core configuration](references/assets/bounded-context/efcore-configuration.md).
