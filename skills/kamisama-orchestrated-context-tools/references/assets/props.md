# Shared project properties

Save as `props.xml` beside the solution. Update `Version` for the release. Match `TargetFramework` and the package versions to the solution.

```xml
<Project>
  <PropertyGroup>
    <TargetFramework>net11.0</TargetFramework>
    <Version>1.0.0</Version>    
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <RootNamespace>$(MSBuildProjectName.Replace(".Abstractions", "").Replace(".Core", "").Replace(".Postgresql", "").Replace(".Sqlite", "").Replace(".SqlServer", "").Replace(".Oracle", ""))</RootNamespace>
  </PropertyGroup>
</Project>
```

Import the file from each project. Adjust the relative path and root namespace for that project.
The KamiSama versions should match the latest version available (currently 11.0.1.11)

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <Import Project="../props.xml" />
  <PropertyGroup>
    <RootNamespace>Example.Catalog</RootNamespace>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="KamiSama.Chassis.Commons.Abstractions" Version="11.0.1.1" />
    <PackageReference Include="KamiSama.Extensions.Core" Version="11.0.1.1" />
  </ItemGroup>
</Project>
```

