namespace RecipeBatchManager.Core.Recipes;

/// <summary>
/// Stores and loads recipes. The domain only says WHAT is needed;
/// where the recipes live (memory, SQL Server) is decided by the implementation.
/// </summary>
public interface IRecipeRepository
{
    IReadOnlyList<Recipe> GetAll();

    void Add(Recipe recipe);

    /// <summary>
    /// Stores changes made to a recipe from this repository, e.g. a new or released version.
    /// </summary>
    void Save(Recipe recipe);
}