using RecipeBatchManager.Core.Recipes;
using RecipeBatchManager.Infrastructure.Recipes;

namespace RecipeBatchManager.Infrastructure.Tests.Recipes;

public class SqlRecipeRepositoryTests
{
    // xUnit creates a new object of this class for EVERY test,
    // so every test starts with a fresh, empty database.
    public SqlRecipeRepositoryTests()
    {
        TestDatabase.Reset();
    }

    [Fact]
    public void Add_StoresRecipe_SoAFreshContextCanReadIt()
    {
        // Arrange
        using var writeContext = TestDatabase.CreateContext();
        var repository = new SqlRecipeRepository(writeContext);

        // Act
        repository.Add(new Recipe("Tomato sauce", "TS-01"));

        // Assert
        var stored = Assert.Single(LoadAllWithFreshContext());
        Assert.Equal("Tomato sauce", stored.Name);
        Assert.Equal("TS-01", stored.ProductCode);
    }

    [Fact]
    public void Save_AfterSecondRelease_StoresObsoleteAndReleasedVersions()
    {
        // Arrange
        using var writeContext = TestDatabase.CreateContext();
        var repository = new SqlRecipeRepository(writeContext);
        var recipe = new Recipe("Tomato sauce", "TS-01");
        repository.Add(recipe);
        recipe.CreateNewVersion();
        recipe.ReleaseDraft();
        recipe.CreateNewVersion();
        recipe.ReleaseDraft();

        // Act
        repository.Save(recipe);

        // Assert
        var stored = Assert.Single(LoadAllWithFreshContext());
        Assert.Equal(2, stored.Versions.Count);
        Assert.Equal(RecipeStatus.Obsolete, stored.Versions.Single(v => v.VersionNo == 1).Status);
        Assert.Equal(RecipeStatus.Released, stored.Versions.Single(v => v.VersionNo == 2).Status);
    }

    [Fact]
    public void Add_WithExistingProductCode_ThrowsAndKeepsOnlyTheFirstRecipe()
    {
        // Arrange
        using var context = TestDatabase.CreateContext();
        var repository = new SqlRecipeRepository(context);
        repository.Add(new Recipe("Tomato sauce", "TS-01"));

        // Act + Assert
        Assert.Throws<InvalidOperationException>(
            () => repository.Add(new Recipe("Tomato soup", "TS-01")));

        Assert.Single(LoadAllWithFreshContext());
    }

    // Reads through a NEW context, so the result must come from SQL Server.
    private static IReadOnlyList<Recipe> LoadAllWithFreshContext()
    {
        using var context = TestDatabase.CreateContext();
        return new SqlRecipeRepository(context).GetAll();
    }
}