# Solution folders

This `.slnx` excerpt groups a bounded context and an API in virtual folders. Replace `Example`, `Catalog` and `CatalogApi` with the solution, context and server names. Set `Path` to each actual project file.

```xml
<Solution>
  <Folder Name="/aspire/" />
  <Folder Name="/modules/" />
  <Folder Name="/modules/catalog/">
    <Project Path="Example.Catalog.Abstractions/Example.Catalog.Abstractions.csproj" />
    <Project Path="Example.Catalog.Core/Example.Catalog.Core.csproj" />
    <Project Path="Example.Catalog.Postgresql/Example.Catalog.Postgresql.csproj" />
  </Folder>
  <Folder Name="/servers/" />
  <Folder Name="/servers/catalog api/">
    <Project Path="Example.CatalogApi.Abstractions/Example.CatalogApi.Abstractions.csproj" />
    <Project Path="Example.CatalogApi.Core/Example.CatalogApi.Core.csproj" />
    <Project Path="Example.CatalogApi.Server/Example.CatalogApi.Server.csproj" />
  </Folder>
</Solution>
```
