using RecipeBatchManager.Core.Recipes;

namespace RecipeBatchManager.Infrastructure.Recipes;

/// <summary>
/// Keeps recipes in memory while the app runs. Everything is lost when the app closes.
/// Replaced by a SQL Server implementation in Milestone 4.
/// </summary>
public class InMemoryRecipeRepository : IRecipeRepository
{
    private readonly List<Recipe> _recipes = new();

    public IReadOnlyList<Recipe> GetAll() => _recipes;

    public void Add(Recipe recipe) => _recipes.Add(recipe);

    // Nothing to do: in memory, the recipe objects ARE the storage.
    public void Save(Recipe recipe)
    {
    }
}