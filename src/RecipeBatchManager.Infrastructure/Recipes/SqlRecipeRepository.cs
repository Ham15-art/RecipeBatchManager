using Microsoft.EntityFrameworkCore;
using RecipeBatchManager.Core.Recipes;
using RecipeBatchManager.Infrastructure.Persistence;

namespace RecipeBatchManager.Infrastructure.Recipes;

/// <summary>
/// Stores recipes in SQL Server through EF Core.
/// </summary>
public class SqlRecipeRepository : IRecipeRepository
{
    private readonly RecipeDbContext _context;

    public SqlRecipeRepository(RecipeDbContext context)
    {
        _context = context;
    }

    public IReadOnlyList<Recipe> GetAll() =>
        _context.Recipes
            .Include(r => r.Versions)
            .OrderBy(r => r.Name)
            .ToList();

    public void Add(Recipe recipe)
    {
        if (_context.Recipes.Any(r => r.ProductCode == recipe.ProductCode))
        {
            throw new InvalidOperationException(
                $"A recipe with product code {recipe.ProductCode} already exists.");
        }

        _context.Recipes.Add(recipe);
        _context.SaveChanges();
    }

    // EF Core tracks every recipe it loaded or added, so it already knows what changed.
    public void Save(Recipe recipe)
    {
        _context.SaveChanges();
    }
}