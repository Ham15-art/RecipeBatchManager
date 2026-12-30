using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace RecipeBatchManager.Infrastructure.Persistence;

/// <summary>
/// Lets the dotnet ef tool create a RecipeDbContext at design time (for migrations).
/// </summary>
public class RecipeDbContextFactory : IDesignTimeDbContextFactory<RecipeDbContext>
{
    public RecipeDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<RecipeDbContext>()
            .UseSqlServer(DatabaseSettings.LocalConnectionString)
            .Options;

        return new RecipeDbContext(options);
    }
}