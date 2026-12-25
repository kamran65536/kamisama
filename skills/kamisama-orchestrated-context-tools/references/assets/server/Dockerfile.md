# Server container image

Build from the solution directory. Replace the project directory, project filename and assembly name together. Match the SDK and runtime versions to `TargetFramework`. The example uses BuildKit for the NuGet cache.

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY . .
WORKDIR "/src/Example.ManagementPanel.Server"
RUN --mount=type=cache,id=nuget,target=/root/.nuget/packages\
    dotnet build "./Example.ManagementPanel.Server.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN --mount=type=cache,id=nuget,target=/root/.nuget/packages\
    dotnet publish "./Example.ManagementPanel.Server.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Example.ManagementPanel.Server.dll"]
```
