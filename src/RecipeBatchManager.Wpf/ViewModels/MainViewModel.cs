namespace RecipeBatchManager.Wpf.ViewModels;

/// <summary>
/// The whole window: one view model per tab.
/// </summary>
public class MainViewModel : ViewModelBase
{
    private const int BatchesTabIndex = 1;

    private int _selectedTabIndex;

    public MainViewModel(RecipesViewModel recipeScreen, BatchesViewModel batchScreen)
    {
        RecipeScreen = recipeScreen;
        BatchScreen = batchScreen;
    }

    public RecipesViewModel RecipeScreen { get; }

    public BatchesViewModel BatchScreen { get; }

    // Which tab is open: 0 = Recipes, 1 = Batches. Bound to the TabControl.
    public int SelectedTabIndex
    {
        get => _selectedTabIndex;
        set
        {
            _selectedTabIndex = value;
            OnPropertyChanged(nameof(SelectedTabIndex));

            if (value == BatchesTabIndex)
            {
                BatchScreen.RefreshRunnableRecipes();
            }
        }
    }
}