using System.Windows;
using Microsoft.EntityFrameworkCore;
using RecipeBatchManager.Core.Recipes;
using RecipeBatchManager.Infrastructure.Persistence;
using RecipeBatchManager.Infrastructure.Recipes;
using RecipeBatchManager.Wpf.ViewModels;

namespace RecipeBatchManager.Wpf;

public partial class App : Application
{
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

        var viewModel = new RecipesViewModel(repository);
        var window = new MainWindow { DataContext = viewModel };
        window.Show();
    }

    private static void SeedDemoDataIfEmpty(IRecipeRepository repository)
    {
        if (repository.GetAll().Count > 0)
        {
            return;
        }

        repository.Add(new Recipe("Tomato sauce", "TS-01"));
        repository.Add(new Recipe("Apple juice", "AJ-02"));
    }
}