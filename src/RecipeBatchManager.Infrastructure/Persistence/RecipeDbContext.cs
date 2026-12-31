using Microsoft.EntityFrameworkCore;
using RecipeBatchManager.Core.Recipes;

namespace RecipeBatchManager.Infrastructure.Persistence;

/// <summary>
/// The database as seen from C#: which classes are stored, and how they map to tables.
/// </summary>
public class RecipeDbContext : DbContext
{
    public RecipeDbContext(DbContextOptions<RecipeDbContext> options) : base(options)
    {
    }

    public DbSet<Recipe> Recipes => Set<Recipe>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Recipe>(recipe =>
        {
            recipe.ToTable("Recipe");
            recipe.HasKey(r => r.Id);
            recipe.Property(r => r.Name).HasMaxLength(100).IsRequired();
            recipe.Property(r => r.ProductCode).HasMaxLength(20).IsRequired();
            recipe.HasIndex(r => r.ProductCode).IsUnique();

            recipe.HasMany(r => r.Versions)
                  .WithOne()
                  .HasForeignKey("RecipeId")
                  .IsRequired();

            recipe.Navigation(r => r.Versions)
                  .HasField("_versions")
                  .UsePropertyAccessMode(PropertyAccessMode.Field);
        });

        modelBuilder.Entity<RecipeVersion>(version =>
        {
            version.ToTable("RecipeVersion", table => table.HasCheckConstraint(
                "CK_RecipeVersion_Status",
                "[Status] IN ('Draft', 'Released', 'Obsolete')"));

            version.HasKey(v => v.Id);
            version.Property(v => v.Status).HasConversion<string>().HasMaxLength(20);
            version.Property(v => v.TargetTemperature).HasPrecision(5, 2);
            version.HasIndex("RecipeId", nameof(RecipeVersion.VersionNo)).IsUnique();
        });
    }
}