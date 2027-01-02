using System.Windows;
using Microsoft.EntityFrameworkCore;
using RecipeBatchManager.Core.Recipes;
using RecipeBatchManager.Infrastructure.Persistence;
using RecipeBatchManager.Infrastructure.Recipes;
using RecipeBatchManager.Wpf.ViewModels;
using System.Windows.Threading;
using RecipeBatchManager.Core.Batches;
using RecipeBatchManager.Infrastructure.Station;

namespace RecipeBatchManager.Wpf;

public partial class App : Application
{
    private DispatcherTimer? _heartbeat;
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Composition root: the ONLY place that chooses concrete classes.
        var options = new DbContextOptionsBuilder<RecipeDbContext>()
            .UseSqlServer(DatabaseSettings.LocalConnectionString)
            .Options;
        var context = new RecipeDbContext(options);
        context.Database.Migrate();

        IRecipeRepository repository = new SqlRecipeRepository(context);
        SeedDemoDataIfEmpty(repository);

        IMixingStation station = new MixingStationSimulator();

        var recipeScreen = new RecipesViewModel(repository);
        var batchScreen = new BatchesViewModel(repository, station);
        var mainViewModel = new MainViewModel(recipeScreen, batchScreen);

        // The heartbeat: one simulated minute per real second.
        _heartbeat = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _heartbeat.Tick += (sender, args) => batchScreen.UpdateStation();
        _heartbeat.Start();

        var window = new MainWindow { DataContext = mainViewModel };
        window.Show();
    }

    private static void SeedDemoDataIfEmpty(IRecipeRepository repository)
    {
        if (repository.GetAll().Count > 0)
        {
            return;
        }

        var tomato = new Recipe("Tomato sauce", "TS-01");
        tomato.CreateNewVersion();
        tomato.SetDraftParameters(75m, 12);
        tomato.ReleaseDraft();
        repository.Add(tomato); 
        
        repository.Add(new Recipe("Apple juice", "AJ-02"));
    }
}