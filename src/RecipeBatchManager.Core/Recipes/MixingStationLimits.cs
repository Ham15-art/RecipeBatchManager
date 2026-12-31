namespace RecipeBatchManager.Core.Recipes;

/// <summary>
/// What the mixing station can physically do. Every recipe parameter must fit inside these limits.
/// </summary>
public static class MixingStationLimits
{
    public static readonly ParameterLimits TargetTemperature = new(20m, 95m);

    public static readonly ParameterLimits MixingTimeMinutes = new(1m, 60m);

    public const decimal DefaultTargetTemperature = 60m;

    public const int DefaultMixingTimeMinutes = 10;
}