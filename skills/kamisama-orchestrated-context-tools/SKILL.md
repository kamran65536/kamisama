---
name: kamisama-orchestrated-context-tools
description: Plan or implement authorized KamiSama scaffolding and integration, including API controllers, bounded-context modules, and database provider registration.
---

# KamiSama Orchestrated Context Tools

Translate the user's plain request into KamiSama template usage and architecture-aware guidance.

## Required References

Before answering a KamiSama template or orchestration request, read:

- [references/structure.md](references/structure.md) for the solution layout and the sample paths for each file. Read the relevant sample before editing.
- [Design Principles](references/design-principles.md) for service flow, bounded-context boundaries and [shared service contracts](references/design-principles.md#shared-service-contracts).
- For operation-specific contracts, see [bounded contexts](references/assets/bounded-context/features.md), [orchestration](references/assets/server/features.md) or [external services](references/assets/externals/features.md).

Treat those references as the source of truth. Do not invent templates, parameters, project dependency rules, or architectural exceptions beyond what they state.

## Default Behavior

For ordinary requests, do not create files, edit files, or run commands. Instead:

1. Identify the matching `dotnet new kamisama-*` templates and the integration edits the request requires. For an existing controller or module, start with the checked-in contracts and registration code.
2. Infer obvious names from the conversation, using PascalCase for C# solution, context, server, panel, category, and type names.
3. Ask only for missing required values and important options that affect generated structure.
4. Include defaults inline when the reference defines them.
5. Show the exact scaffold commands when a template is applicable. For source edits, describe the controller, module, or host registration changes.
6. Stop and wait.

Execute commands only when the user explicitly authorizes execution in the current turn.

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

## Question Style

Keep questions brief and bounded. Prefer a numbered list with one property per line.

Ask for optional properties only when they materially affect the output, such as `UseProps`, `PropsPath`, provider choice, or client project generation. Bootstrap wiring is a compatibility option for the structure scheduled for deprecation.

Do not overexplain architecture. Mention a boundary only when it changes the command choice or prevents a requested dependency, such as:

- Bounded contexts must not interact with or reference each other, including Abstractions projects.
- Cross-BC orchestration belongs in `XPanel.Core`; panel contracts must map all BC types, even when identical.
- Each `XPanel.Server` owns its module initialization; `Solution.Initialization.Server` runs database initializers once.
- The `kamisama-bootstrap` template and Bootstrap project structure will be deprecated; retain their documentation for compatibility.
- Repository abstractions and implementations stay internal to `BC.Core`.

## Command Preview

Render command previews as PowerShell blocks.

Use these template names:

- `kamisama-solution`
- `kamisama-bootstrap` (will be deprecated, together with the Bootstrap project structure)
- `kamisama-bc`
- `kamisama-provider`
- `kamisama-server`
- `kamisama-aspire-local`
- `kamisama-crud`
- `kamisama-delete-button`
- `kamisama-feature`
- `kamisama-panel-crud`
- `kamisama-type`

No dedicated initialization template is documented. Do not invent a template or parameter for `Solution.Initialization.Server`. If architecture and template output conflict, ask the user before resolving the conflict.

If several templates are needed, show them in the likely execution order. Do not imply they have been run.

## Examples

For "I want a solution named example", ask for:

1. `CreateSolutionDirectory`? default `false`
2. Use `props.xml`? default `false`

Then preview:

```powershell
dotnet new kamisama-solution -n Example --CreateSolutionDirectory <true|false> --UseProps <true|false>
```

For "add PostgreSQL support for notifications", ask for:

1. Use `props.xml`? default `false`
2. `PropsPath`? default `../props.xml`
3. `CoreProject` path? for example `../Notifications.Core/Notifications.Core.csproj`

Then preview:

```powershell
dotnet new kamisama-provider --Context Notifications --Provider Postgresql --CoreProject "../Notifications.Core/Notifications.Core.csproj" --UseProps <true|false> --PropsPath "../props.xml"
```
