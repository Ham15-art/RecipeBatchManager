namespace RecipeBatchManager.Core.Recipes;

/// <summary>
/// A recipe and all its versions. Guards the rules that concern several versions,
/// e.g. "at most one Draft" and "exactly one Released version".
/// </summary>
public class Recipe
{
    private readonly List<RecipeVersion> _versions = new();

    public int Id { get; private set; }
    public string Name { get; }
    public string ProductCode { get; }

    public IReadOnlyList<RecipeVersion> Versions => _versions;

    public RecipeVersion? ReleasedVersion => FindVersion(RecipeStatus.Released);
    public RecipeVersion? DraftVersion => FindVersion(RecipeStatus.Draft);

    public Recipe(string name, string productCode)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name must not be empty.", nameof(name));
        }

        if (string.IsNullOrWhiteSpace(productCode))
        {
            throw new ArgumentException("Product code must not be empty.", nameof(productCode));
        }

        Name = name;
        ProductCode = productCode;
    }

    public RecipeVersion CreateNewVersion()
    {
        if (FindVersion(RecipeStatus.Draft) != null)
        {
            throw new InvalidOperationException(
                "A draft already exists. Release it before creating a new version.");
        }

        var version = new RecipeVersion(_versions.Count + 1);

        // A new draft starts from the released values, not from a blank page.
        if (ReleasedVersion is not null)
        {
            version.SetParameters(ReleasedVersion.TargetTemperature, ReleasedVersion.MixingTimeMinutes);
        }
        _versions.Add(version);
        return version;
    }

    public void ReleaseDraft()
    {
        var draft = FindVersion(RecipeStatus.Draft);
        if (draft == null)
        {
            throw new InvalidOperationException("There is no draft to release.");
        }

        var previous = ReleasedVersion;
        if (previous != null)
        {
            previous.MakeObsolete();
        }

        draft.Release();
    }
    public void SetDraftParameters(decimal targetTemperature, int mixingTimeMinutes)
    {
        var draft = FindVersion(RecipeStatus.Draft);
        if (draft is null)
        {
            throw new InvalidOperationException(
                "There is no draft to change. Create a new version first.");
        }

        draft.SetParameters(targetTemperature, mixingTimeMinutes);
    }
    private RecipeVersion? FindVersion(RecipeStatus status) =>
        _versions.SingleOrDefault(v => v.Status == status);
}