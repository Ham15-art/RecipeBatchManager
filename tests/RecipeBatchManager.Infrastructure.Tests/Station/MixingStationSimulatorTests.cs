using RecipeBatchManager.Core.Batches;
using RecipeBatchManager.Core.Recipes;
using RecipeBatchManager.Infrastructure.Station;

namespace RecipeBatchManager.Infrastructure.Tests.Station;

public class MixingStationSimulatorTests
{
    [Fact]
    public void Start_WithDraftVersion_Throws()
    {
        // Arrange
        var recipe = new Recipe("Tomato sauce", "TS-01");
        var draft = recipe.CreateNewVersion();
        var station = new MixingStationSimulator();

        // Act + Assert
        Assert.Throws<InvalidOperationException>(() => station.Start(draft));
    }

    [Fact]
    public void Start_WithReleasedVersion_BeginsHeatingAtAmbientTemperature()
    {
        // Arrange
        var station = new MixingStationSimulator();

        // Act
        station.Start(CreateReleasedVersion(75m, 12));

        // Assert
        Assert.Equal(MixingPhase.Heating, station.Phase);
        Assert.Equal(MixingStationSimulator.AmbientTemperature, station.CurrentTemperature);
    }

    [Fact]
    public void Update_WhileHeating_RaisesTemperatureByOneStep()
    {
        // Arrange
        var station = new MixingStationSimulator();
        station.Start(CreateReleasedVersion(75m, 12));

        // Act
        station.Update();

        // Assert
        Assert.Equal(25m, station.CurrentTemperature);
    }

    [Fact]
    public void Update_NearTarget_StopsExactlyAtTargetAndStartsMixing()
    {
        // Arrange
        var station = new MixingStationSimulator();
        station.Start(CreateReleasedVersion(72m, 12));

        // Act
        UpdateTimes(station, 11);

        // Assert
        Assert.Equal(72m, station.CurrentTemperature);
        Assert.Equal(MixingPhase.Mixing, station.Phase);
    }

    [Fact]
    public void FullRun_75DegreesAnd12Minutes_IsDoneAfterExactly23Updates()
    {
        // Arrange
        var station = new MixingStationSimulator();
        station.Start(CreateReleasedVersion(75m, 12));

        // Act + Assert
        UpdateTimes(station, 22);
        Assert.NotEqual(MixingPhase.Done, station.Phase);

        station.Update();
        Assert.Equal(MixingPhase.Done, station.Phase);
    }

    [Fact]
    public void Start_WhileRunning_Throws()
    {
        // Arrange
        var station = new MixingStationSimulator();
        var version = CreateReleasedVersion(75m, 12);
        station.Start(version);

        // Act + Assert
        Assert.Throws<InvalidOperationException>(() => station.Start(version));
    }

    private static RecipeVersion CreateReleasedVersion(decimal temperature, int minutes)
    {
        var recipe = new Recipe("Tomato sauce", "TS-01");
        recipe.CreateNewVersion();
        recipe.SetDraftParameters(temperature, minutes);
        recipe.ReleaseDraft();
        return recipe.ReleasedVersion!;
    }

    private static void UpdateTimes(IMixingStation station, int count)
    {
        for (var i = 0; i < count; i++)
        {
            station.Update();
        }
    }
}