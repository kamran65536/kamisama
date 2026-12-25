# Database initializer

Existing KamiSama database initializers may derive from `DatabaseInitializerBase<T>`. Register them in the [initialization server](initialization-program.md).

This example uses the KamiSama Locations module. Match the JSON file and seed records to your data. Include the seed file under `Assets` in the published output.

```csharp
using System.Text.Json;
using KamiSama.Modules.Locations.Entities;
using KamiSama.Modules.Locations.Repositories.Database;
using KamiSama.Repositories.EntityFrameworkCore.Initialization;

namespace Example.Initialization.Server.Initializers;

public sealed class LocationsInitializer(LocationsDbContext context) : DatabaseInitializerBase<LocationsDbContext>(context)
{
    protected override async Task InitializeDataAsync(CancellationToken ct)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Assets", "locations.json");
        await using var stream = File.OpenRead(path);
        var provinces = await JsonSerializer.DeserializeAsync<ProvinceSeed[]>(stream, cancellationToken: ct)
            ?? throw new InvalidDataException("Locations seed is empty.");

        foreach (var entry in provinces)
        {
            var province = await TryAdd<Province>(x => x.Id == entry.Id || x.Name == entry.Name,
                new Province { Id = entry.Id, Name = entry.Name }, ct);

            foreach (var city in entry.Cities)
            {
                await TryAdd<City>(x => x.Id == city.Id || (x.Name == city.Name && x.Province.Id == province.Id),
                    new City { Id = city.Id, Name = city.Name, Province = province }, ct);
            }
        }
    }

    protected override Task InitializeTestDataAsync(CancellationToken ct) => Task.CompletedTask;

    private sealed record ProvinceSeed(Guid Id, string Name, CitySeed[] Cities);
    private sealed record CitySeed(Guid Id, string Name);
}
```

