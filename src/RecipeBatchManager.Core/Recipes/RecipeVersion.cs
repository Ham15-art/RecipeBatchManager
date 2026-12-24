namespace RecipeBatchManager.Core.Recipes;

/// <summary>
/// One edition of a recipe. Lifecycle: Draft → Released → Obsolete.
/// </summary>
public class RecipeVersion
{
    public int VersionNo { get; }
    public RecipeStatus Status { get; private set; }

    public RecipeVersion(int versionNo)
    {
        if (versionNo < 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(versionNo), versionNo, "Version number must be 1 or higher.");
        }

        VersionNo = versionNo;
        Status = RecipeStatus.Draft;
    }

    public void Release()
    {
        if (Status != RecipeStatus.Draft)
        {
            throw new InvalidOperationException(
                $"Only a Draft can be released. Current status: {Status}.");
        }

        Status = RecipeStatus.Released;
    }

    public void MakeObsolete()
    {
        if (Status != RecipeStatus.Released)
        {
            throw new InvalidOperationException(
                $"Only a Released version can be made obsolete. Current status: {Status}.");
        }

        Status = RecipeStatus.Obsolete;
    }
}