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
}