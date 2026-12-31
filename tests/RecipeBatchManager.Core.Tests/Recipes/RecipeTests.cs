using RecipeBatchManager.Core.Recipes;

namespace RecipeBatchManager.Core.Tests.Recipes;

public class RecipeTests
{
    // Rule 1: name and product code must not be empty
    [Theory]
    [InlineData("", "TS-01")]
    [InlineData("   ", "TS-01")]
    [InlineData("Tomato sauce", "")]
    [InlineData("Tomato sauce", "   ")]
    public void Constructor_WithEmptyNameOrProductCode_Throws(string name, string productCode)
    {
        Assert.Throws<ArgumentException>(() => new Recipe(name, productCode));
    }

    // Rule 2 (+ rule 7 for the "nothing released yet" case)
    [Fact]
    public void Constructor_NewRecipe_HasNameAndNoVersions()
    {
        var recipe = new Recipe("Tomato sauce", "TS-01");

        Assert.Equal("Tomato sauce", recipe.Name);
        Assert.Equal("TS-01", recipe.ProductCode);
        Assert.Empty(recipe.Versions);
        Assert.Null(recipe.ReleasedVersion);
    }

    // Rule 3: the first new version is a Draft with number 1
    [Fact]
    public void CreateNewVersion_OnNewRecipe_CreatesDraftVersionOne()
    {
        var recipe = CreateRecipe();

        var version = recipe.CreateNewVersion();

        Assert.Equal(1, version.VersionNo);
        Assert.Equal(RecipeStatus.Draft, version.Status);
        Assert.Contains(version, recipe.Versions);
    }

    // Rule 3: numbers continue 1, 2, 3...
    [Fact]
    public void CreateNewVersion_AfterRelease_CreatesNextNumber()
    {
        var recipe = CreateRecipe();
        recipe.CreateNewVersion();
        recipe.ReleaseDraft();

        var second = recipe.CreateNewVersion();

        Assert.Equal(2, second.VersionNo);
    }

    // Rule 4: only one Draft at a time
    [Fact]
    public void CreateNewVersion_WhileDraftExists_Throws()
    {
        var recipe = CreateRecipe();
        recipe.CreateNewVersion();

        Assert.Throws<InvalidOperationException>(() => recipe.CreateNewVersion());
    }

    // Rule 5: releasing the draft retires the previous release
    [Fact]
    public void ReleaseDraft_WithPreviousRelease_ObsoletesThePreviousOne()
    {
        var recipe = CreateRecipe();
        var first = recipe.CreateNewVersion();
        recipe.ReleaseDraft();
        var second = recipe.CreateNewVersion();

        recipe.ReleaseDraft();

        Assert.Equal(RecipeStatus.Obsolete, first.Status);
        Assert.Equal(RecipeStatus.Released, second.Status);
        Assert.Same(second, recipe.ReleasedVersion);
    }

    // Rule 6: nothing to release
    [Fact]
    public void ReleaseDraft_WithoutDraft_Throws()
    {
        var recipe = CreateRecipe();

        Assert.Throws<InvalidOperationException>(() => recipe.ReleaseDraft());
    }

    // testing after adding two new parameters into RecipeVersion

    [Fact]
    public void SetDraftParameters_WithDraft_ChangesTheDraft()
    {
        // Arrange
        var recipe = new Recipe("Tomato sauce", "TS-01");
        var draft = recipe.CreateNewVersion();

        // Act
        recipe.SetDraftParameters(75m, 12);

        // Assert
        Assert.Equal(75m, draft.TargetTemperature);
        Assert.Equal(12, draft.MixingTimeMinutes);
    }

    [Fact]
    public void SetDraftParameters_WithOnlyReleasedVersion_Throws()
    {
        // Arrange
        var recipe = new Recipe("Tomato sauce", "TS-01");
        recipe.CreateNewVersion();
        recipe.ReleaseDraft();

        // Act + Assert
        Assert.Throws<InvalidOperationException>(() => recipe.SetDraftParameters(75m, 12));
    }

    [Fact]
    public void CreateNewVersion_AfterRelease_CopiesReleasedParameters()
    {
        // Arrange
        var recipe = new Recipe("Tomato sauce", "TS-01");
        recipe.CreateNewVersion();
        recipe.SetDraftParameters(75m, 12);
        recipe.ReleaseDraft();

        // Act
        var newDraft = recipe.CreateNewVersion();

        // Assert
        Assert.Equal(75m, newDraft.TargetTemperature);
        Assert.Equal(12, newDraft.MixingTimeMinutes);
    }

    [Fact]
    public void SetDraftParameters_AfterRelease_LeavesReleasedVersionUnchanged()
    {
        // Arrange
        var recipe = new Recipe("Tomato sauce", "TS-01");
        recipe.CreateNewVersion();
        recipe.SetDraftParameters(75m, 12);
        recipe.ReleaseDraft();
        recipe.CreateNewVersion();

        // Act
        recipe.SetDraftParameters(80m, 15);

        // Assert
        Assert.Equal(75m, recipe.ReleasedVersion!.TargetTemperature);
        Assert.Equal(12, recipe.ReleasedVersion.MixingTimeMinutes);
    }

    // --- Helper ---

    private static Recipe CreateRecipe() => new Recipe("Tomato sauce", "TS-01");
}