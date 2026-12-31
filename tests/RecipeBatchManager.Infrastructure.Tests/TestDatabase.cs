using Microsoft.EntityFrameworkCore;
using RecipeBatchManager.Infrastructure.Persistence;

namespace RecipeBatchManager.Infrastructure.Tests;

/// <summary>
/// Gives tests their own database, separate from the one the app uses.
/// </summary>
internal static class TestDatabase
{
    private const string ConnectionString =
        @"Server=(localdb)\MSSQLLocalDB;Database=RecipeBatchManager_Tests;Trusted_Connection=True;";

    // Every call returns a NEW context, with an empty change tracker.
    public static RecipeDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<RecipeDbContext>()
            .UseSqlServer(ConnectionString)
            .Options;

        return new RecipeDbContext(options);
    }

    // Throws the old test database away and builds a fresh, empty one.
    public static void Reset()
    {
        using var context = CreateContext();
        context.Database.EnsureDeleted();
        context.Database.Migrate();
    }
}