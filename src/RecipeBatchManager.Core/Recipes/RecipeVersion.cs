namespace RecipeBatchManager.Core.Recipes;

/// <summary>
/// One edition of a recipe. Lifecycle: Draft → Released → Obsolete.
/// </summary>
public class RecipeVersion
{
    public int Id { get; private set; }
    public int VersionNo { get; }
    public RecipeStatus Status { get; private set; }
    public decimal TargetTemperature { get; private set; } = MixingStationLimits.DefaultTargetTemperature;
    public int MixingTimeMinutes { get; private set; } = MixingStationLimits.DefaultMixingTimeMinutes;
    internal RecipeVersion(int versionNo)
    {
        if (versionNo < 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(versionNo), versionNo, "Version number must be 1 or higher.");
        }

        VersionNo = versionNo;
        Status = RecipeStatus.Draft;
    }

    internal void Release()
    {
        if (Status != RecipeStatus.Draft)
        {
            throw new InvalidOperationException(
                $"Only a Draft can be released. Current status: {Status}.");
        }

        Status = RecipeStatus.Released;
    }

    internal void MakeObsolete()
    {
        if (Status != RecipeStatus.Released)
        {
            throw new InvalidOperationException(
                $"Only a Released version can be made obsolete. Current status: {Status}.");
        }

        Status = RecipeStatus.Obsolete;
    }
    internal void SetParameters(decimal targetTemperature, int mixingTimeMinutes)
    {
        if (Status != RecipeStatus.Draft)
        {
            throw new InvalidOperationException(
                $"Only a draft can be changed, but version {VersionNo} is {Status}.");
        }

        if (!MixingStationLimits.TargetTemperature.Contains(targetTemperature))
        {
            throw new ArgumentOutOfRangeException(nameof(targetTemperature), targetTemperature,
                $"Target temperature must be between {MixingStationLimits.TargetTemperature.Min} " +
                $"and {MixingStationLimits.TargetTemperature.Max} °C.");
        }

        if (!MixingStationLimits.MixingTimeMinutes.Contains(mixingTimeMinutes))
        {
            throw new ArgumentOutOfRangeException(nameof(mixingTimeMinutes), mixingTimeMinutes,
                $"Mixing time must be between {MixingStationLimits.MixingTimeMinutes.Min} " +
                $"and {MixingStationLimits.MixingTimeMinutes.Max} minutes.");
        }

        TargetTemperature = targetTemperature;
        MixingTimeMinutes = mixingTimeMinutes;
    }
}