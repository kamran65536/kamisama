# Entity configuration

Use a dedicated `IEntityTypeConfiguration<TEntity>` class in `Repositories/Configuration` only for a required rule that [conventions and attributes](entity.md#keys-and-relationships) cannot express. Keep per-entity Fluent API rules in the configuration classes.

This example maps a composite key and an explicit cascade rule on a link entity. Replace the three key fields, navigation and delete behavior with the required mapping.

```csharp
using Example.Catalog.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Example.Catalog.Repositories.Configuration;

internal sealed class GroupItemConfiguration : IEntityTypeConfiguration<GroupItem>
{
    public void Configure(EntityTypeBuilder<GroupItem> builder)
    {
        builder.HasKey(x => new { x.GroupId, x.ItemId, x.IsPrimary });
        builder.HasOne(x => x.Item)
            .WithMany()
            .HasForeignKey(x => x.ItemId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
```

## Registration and verification

Register configuration classes in [OnModelCreating](dbcontext.md) with `modelBuilder.ApplyConfigurationsFromAssembly(typeof(BoundedContextDbContext).Assembly)`. The provider-neutral context type points provider subclasses at the Core assembly.

When refactoring, inspect the EF model and provider-generated schema for changes in table names, relationship cardinality, foreign keys, indexes, key generation, and delete behavior.

## Design Note
only state configurations that is not done by efcore automatically. No default index or key, not foreignkey mapping, no default delete behavior. only if you "need" or "asked" explicitly to change the delete behavior.