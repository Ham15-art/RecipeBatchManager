using RecipeBatchManager.Core.Recipes;

namespace RecipeBatchManager.Core.Tests.Recipes;

public class RecipeVersionTests
{
    // Rule 1: a new version starts as Draft
    [Fact]
    public void Constructor_NewVersion_StartsAsDraft()
    {
        var version = new RecipeVersion(1);

        Assert.Equal(1, version.VersionNo);
        Assert.Equal(RecipeStatus.Draft, version.Status);
    }

    // Rule 2: the version number must be 1 or higher
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_WithVersionNoBelowOne_Throws(int versionNo)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new RecipeVersion(versionNo));
    }

    // Rule 3: Release turns a Draft into Released
    [Fact]
    public void Release_WhenDraft_BecomesReleased()
    {
        var version = CreateDraft();

        version.Release();

        Assert.Equal(RecipeStatus.Released, version.Status);
    }

    // Rule 4: releasing something that is not a Draft is refused
    [Fact]
    public void Release_WhenAlreadyReleased_Throws()
    {
        var version = CreateReleased();

        Assert.Throws<InvalidOperationException>(() => version.Release());
    }

    [Fact]
    public void Release_WhenObsolete_Throws()
    {
        var version = CreateObsolete();

        Assert.Throws<InvalidOperationException>(() => version.Release());
    }

    // Rule 5: MakeObsolete turns Released into Obsolete
    [Fact]
    public void MakeObsolete_WhenReleased_BecomesObsolete()
    {
        var version = CreateReleased();

        version.MakeObsolete();

        Assert.Equal(RecipeStatus.Obsolete, version.Status);
    }

    // Rule 6: a Draft cannot become obsolete
    [Fact]
    public void MakeObsolete_WhenDraft_Throws()
    {
        var version = CreateDraft();

        Assert.Throws<InvalidOperationException>(() => version.MakeObsolete());
    }

    // --- Helpers: create a version in a given state ---

    private static RecipeVersion CreateDraft() => new RecipeVersion(1);

    private static RecipeVersion CreateReleased()
    {
        var version = CreateDraft();
        version.Release();
        return version;
    }

    private static RecipeVersion CreateObsolete()
    {
        var version = CreateReleased();
        version.MakeObsolete();
        return version;
    }
}