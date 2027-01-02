using RecipeBatchManager.Core.Recipes;

namespace RecipeBatchManager.Core.Batches;

/// <summary>
/// The mixing station as the batch screen sees it: real machine or simulator.
/// </summary>
public interface IMixingStation
{
    MixingPhase Phase { get; }

    decimal CurrentTemperature { get; }

    int RemainingMixingMinutes { get; }

    void Start(RecipeVersion version);

    void Update();

    void Stop();
}