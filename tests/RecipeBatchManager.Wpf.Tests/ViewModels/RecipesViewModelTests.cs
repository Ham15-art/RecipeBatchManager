using RecipeBatchManager.Core.Recipes;
using RecipeBatchManager.Infrastructure.Recipes;
using RecipeBatchManager.Wpf.ViewModels;

namespace RecipeBatchManager.Wpf.Tests.ViewModels;

public class RecipesViewModelTests
{
    // Loading: the screen starts with what the repository already has
    [Fact]
    public void Constructor_LoadsExistingRecipesFromRepository()
    {
        var repository = new InMemoryRecipeRepository();
        repository.Add(new Recipe("Tomato sauce", "TS-01"));

        var vm = new RecipesViewModel(repository);

        var recipe = Assert.Single(vm.Recipes);
        Assert.Equal("Tomato sauce", recipe.Name);
    }

    // Interlock: Add is disabled until both fields contain real text
    [Theory]
    [InlineData("", "")]
    [InlineData("", "TS-01")]
    [InlineData("Tomato sauce", "")]
    [InlineData("   ", "TS-01")]
    public void AddRecipeCommand_WithMissingInput_CannotExecute(string name, string productCode)
    {
        var vm = CreateViewModel();

        vm.NewName = name;
        vm.NewProductCode = productCode;

        Assert.False(vm.AddRecipeCommand.CanExecute(null));
    }

    [Fact]
    public void AddRecipeCommand_WithNameAndProductCode_CanExecute()
    {
        var vm = CreateViewModel();

        vm.NewName = "Tomato sauce";
        vm.NewProductCode = "TS-01";

        Assert.True(vm.AddRecipeCommand.CanExecute(null));
    }

    // The action: stored, shown, fields cleared
    [Fact]
    public void AddRecipeCommand_Execute_AddsRecipeAndClearsInput()
    {
        var repository = new InMemoryRecipeRepository();
        var vm = new RecipesViewModel(repository);
        vm.NewName = "Tomato sauce";
        vm.NewProductCode = "TS-01";

        vm.AddRecipeCommand.Execute(null);

        Assert.Single(repository.GetAll());               // stored
        Assert.Single(vm.Recipes);                        // shown
        Assert.Equal("", vm.NewName);                     // input cleared
        Assert.Equal("", vm.NewProductCode);
        Assert.Equal("", vm.ErrorMessage);
    }

    // Defense in depth: even if Add is forced, the domain refuses and the error is shown
    [Fact]
    public void AddRecipeCommand_ExecuteWithInvalidInput_ShowsDomainError()
    {
        var repository = new InMemoryRecipeRepository();
        var vm = new RecipesViewModel(repository);
        vm.NewName = "Tomato sauce";
        vm.NewProductCode = "   ";

        vm.AddRecipeCommand.Execute(null);                // bypasses the interlock on purpose

        Assert.Empty(repository.GetAll());                // nothing stored
        Assert.Contains("Product code", vm.ErrorMessage); // the domain's message is shown
    }

    // Notifications: the screen must be told when values change
    [Fact]
    public void NewName_WhenSet_RaisesPropertyChanged()
    {
        var vm = CreateViewModel();
        var changed = new List<string?>();
        vm.PropertyChanged += (sender, e) => changed.Add(e.PropertyName);

        vm.NewName = "Tomato sauce";

        Assert.Contains("NewName", changed);
    }

    [Fact]
    public void NewName_WhenSet_RaisesCanExecuteChanged()
    {
        var vm = CreateViewModel();
        var raised = false;
        vm.AddRecipeCommand.CanExecuteChanged += (sender, e) => raised = true;

        vm.NewName = "Tomato sauce";

        Assert.True(raised);
    }

    // --- Helper ---

    private static RecipesViewModel CreateViewModel() =>
        new RecipesViewModel(new InMemoryRecipeRepository());

    // --- Versions ---

    [Fact]
    public void VersionCommands_WithoutSelection_CannotExecute()
    {
        var vm = CreateViewModel();

        Assert.False(vm.CreateVersionCommand.CanExecute(null));
        Assert.False(vm.ReleaseDraftCommand.CanExecute(null));
    }

    [Fact]
    public void SelectRecipe_WithoutVersions_CanCreateButNotRelease()
    {
        var repository = new InMemoryRecipeRepository();
        var recipe = new Recipe("Tomato sauce", "TS-01");
        repository.Add(recipe);
        var vm = new RecipesViewModel(repository);

        vm.SelectedRecipe = recipe;

        Assert.Empty(vm.SelectedVersions);
        Assert.True(vm.CreateVersionCommand.CanExecute(null));
        Assert.False(vm.ReleaseDraftCommand.CanExecute(null));
    }

    [Fact]
    public void CreateVersion_ShowsDraft_AndSwapsInterlocks()
    {
        var repository = new InMemoryRecipeRepository();
        var recipe = new Recipe("Tomato sauce", "TS-01");
        repository.Add(recipe);
        var vm = new RecipesViewModel(repository);
        vm.SelectedRecipe = recipe;

        vm.CreateVersionCommand.Execute(null);

        var version = Assert.Single(vm.SelectedVersions);
        Assert.Equal(RecipeStatus.Draft, version.Status);
        Assert.False(vm.CreateVersionCommand.CanExecute(null));   // rule 4: one draft at a time
        Assert.True(vm.ReleaseDraftCommand.CanExecute(null));
    }

    [Fact]
    public void ReleaseDraft_ShowsReleased_AndSwapsInterlocks()
    {
        var repository = new InMemoryRecipeRepository();
        var recipe = new Recipe("Tomato sauce", "TS-01");
        repository.Add(recipe);
        var vm = new RecipesViewModel(repository);
        vm.SelectedRecipe = recipe;
        vm.CreateVersionCommand.Execute(null);

        vm.ReleaseDraftCommand.Execute(null);

        var version = Assert.Single(vm.SelectedVersions);
        Assert.Equal(RecipeStatus.Released, version.Status);
        Assert.True(vm.CreateVersionCommand.CanExecute(null));    // a new draft is allowed again
        Assert.False(vm.ReleaseDraftCommand.CanExecute(null));    // rule 6: nothing left to release
    }

    [Fact]
    public void SelectingAnotherRecipe_ShowsItsOwnVersions()
    {
        var repository = new InMemoryRecipeRepository();
        var tomato = new Recipe("Tomato sauce", "TS-01");
        var apple = new Recipe("Apple juice", "AJ-02");
        repository.Add(tomato);
        repository.Add(apple);
        var vm = new RecipesViewModel(repository);
        vm.SelectedRecipe = tomato;
        vm.CreateVersionCommand.Execute(null);                    // tomato now has v1

        vm.SelectedRecipe = apple;
        Assert.Empty(vm.SelectedVersions);                         // apple has none

        vm.SelectedRecipe = tomato;
        Assert.Single(vm.SelectedVersions);                        // back to tomato: v1 again
    }

    [Fact]
    public void SaveParametersCommand_WithoutDraft_CannotExecute()
    {
        // Arrange
        var recipe = new Recipe("Tomato sauce", "TS-01");
        recipe.CreateNewVersion();
        recipe.ReleaseDraft();
        var viewModel = CreateViewModelWith(recipe);

        // Act
        viewModel.SelectedRecipe = recipe;

        // Assert
        Assert.False(viewModel.SaveParametersCommand.CanExecute(null));
    }

    [Fact]
    public void SaveParameters_WithValidValues_StoresThemInTheDraft()
    {
        // Arrange
        var recipe = new Recipe("Tomato sauce", "TS-01");
        var draft = recipe.CreateNewVersion();
        var viewModel = CreateViewModelWith(recipe);
        viewModel.SelectedRecipe = recipe;
        viewModel.DraftTargetTemperature = 75m;
        viewModel.DraftMixingTimeMinutes = 12;

        // Act
        viewModel.SaveParametersCommand.Execute(null);

        // Assert
        Assert.Equal(75m, draft.TargetTemperature);
        Assert.Equal(12, draft.MixingTimeMinutes);
        Assert.Equal("", viewModel.ErrorMessage);
    }

    [Fact]
    public void SaveParameters_OutsideLimits_ShowsErrorAndResetsTheField()
    {
        // Arrange
        var recipe = new Recipe("Tomato sauce", "TS-01");
        recipe.CreateNewVersion();
        var viewModel = CreateViewModelWith(recipe);
        viewModel.SelectedRecipe = recipe;
        viewModel.DraftTargetTemperature = 150m;

        // Act
        viewModel.SaveParametersCommand.Execute(null);

        // Assert
        Assert.NotEqual("", viewModel.ErrorMessage);
        Assert.Equal(MixingStationLimits.DefaultTargetTemperature, viewModel.DraftTargetTemperature);
    }

    private static RecipesViewModel CreateViewModelWith(Recipe recipe)
    {
        var repository = new InMemoryRecipeRepository();
        repository.Add(recipe);
        return new RecipesViewModel(repository);
    }
}