using System.Windows;
using RecipeBatchManager.Core.Recipes;
using RecipeBatchManager.Infrastructure.Recipes;
using RecipeBatchManager.Wpf.ViewModels;

namespace RecipeBatchManager.Wpf;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Composition root: the ONLY place that chooses concrete classes.
        IRecipeRepository repository = new InMemoryRecipeRepository();
        SeedDemoData(repository);

        var viewModel = new RecipesViewModel(repository);
        var window = new MainWindow { DataContext = viewModel };
        window.Show();
    }

    private static void SeedDemoData(IRecipeRepository repository)
    {
        repository.Add(new Recipe("Tomato sauce", "TS-01"));
        repository.Add(new Recipe("Apple juice", "AJ-02"));
    }
}