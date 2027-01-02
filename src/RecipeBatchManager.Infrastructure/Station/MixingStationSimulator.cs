using RecipeBatchManager.Core.Batches;
using RecipeBatchManager.Core.Recipes;

namespace RecipeBatchManager.Infrastructure.Station;

/// <summary>
/// A pretend mixing station. Each Update() moves it one simulated minute forward.
/// </summary>
public class MixingStationSimulator : IMixingStation
{
    public const decimal AmbientTemperature = 20m;
    public const decimal HeatingPerMinute = 5m;

    private decimal _targetTemperature;

    public MixingPhase Phase { get; private set; } = MixingPhase.Idle;

    public decimal CurrentTemperature { get; private set; } = AmbientTemperature;

    public int RemainingMixingMinutes { get; private set; }

    public void Start(RecipeVersion version)
    {
        if (version.Status != RecipeStatus.Released)
        {
            throw new InvalidOperationException(
                $"Only a released version can run, but version {version.VersionNo} is {version.Status}.");
        }

        if (Phase == MixingPhase.Heating || Phase == MixingPhase.Mixing)
        {
            throw new InvalidOperationException("The station is already running a batch.");
        }

        _targetTemperature = version.TargetTemperature;
        RemainingMixingMinutes = version.MixingTimeMinutes;
        CurrentTemperature = AmbientTemperature;
        Phase = MixingPhase.Heating;
    }

    public void Update()
    {
        switch (Phase)
        {
            case MixingPhase.Heating:
                CurrentTemperature = Math.Min(CurrentTemperature + HeatingPerMinute, _targetTemperature);
                if (CurrentTemperature == _targetTemperature)
                {
                    Phase = MixingPhase.Mixing;
                }
                break;

            case MixingPhase.Mixing:
                RemainingMixingMinutes--;
                if (RemainingMixingMinutes == 0)
                {
                    Phase = MixingPhase.Done;
                }
                break;
        }
    }

    public void Stop()
    {
        Phase = MixingPhase.Idle;
        RemainingMixingMinutes = 0;
    }
}