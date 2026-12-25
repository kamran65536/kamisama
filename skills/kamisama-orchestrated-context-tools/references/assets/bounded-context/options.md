# Bounded context options

The source options type has no properties. Add only settings defined by the module configuration.

```csharp
using Microsoft.Extensions.Configuration; //if needed

namespace Example.Catalog;

/// <summary>
/// class description
/// </summary>
internal class CatalogOptions
{
	/// <summary>
	/// description
	/// </summary>
	[ConfigurationKeyName("something")]
	public int Something { get; set; } = 10;
}
```

For a module with settings, accept `IConfigurationSection moduleSection` in its constructor and bind the section inside `ConfigureServices` with `services.Configure<XOptions>(moduleSection)`. Use `ConfigurationKeyName` when a setting's external name differs from the property name.

```csharp
services.Configure<CatalogOptions>(moduleSection);
```

## Desgin Note

all configs should have default value.