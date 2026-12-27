using System.Collections.ObjectModel;
using RecipeBatchManager.Core.Recipes;

namespace RecipeBatchManager.Wpf.ViewModels;

/// <summary>
/// Everything the recipe screen shows and does, without knowing the screen itself.
/// </summary>
public class RecipesViewModel : ViewModelBase
{
    private readonly IRecipeRepository _repository;
    private string _newName = "";
    private string _newProductCode = "";
    private string _errorMessage = "";

    public RecipesViewModel(IRecipeRepository repository)
    {
        _repository = repository;
        Recipes = new ObservableCollection<Recipe>(_repository.GetAll());
        AddRecipeCommand = new RelayCommand(AddRecipe, CanAddRecipe);
    }

    public ObservableCollection<Recipe> Recipes { get; }

    public RelayCommand AddRecipeCommand { get; }

    public string NewName
    {
        get => _newName;
        set
        {
            _newName = value;
            OnPropertyChanged(nameof(NewName));
            AddRecipeCommand.RaiseCanExecuteChanged();
        }
    }

    public string NewProductCode
    {
        get => _newProductCode;
        set
        {
            _newProductCode = value;
            OnPropertyChanged(nameof(NewProductCode));
            AddRecipeCommand.RaiseCanExecuteChanged();
        }
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        private set
        {
            _errorMessage = value;
            OnPropertyChanged(nameof(ErrorMessage));
        }
    }

    private bool CanAddRecipe() =>
        !string.IsNullOrWhiteSpace(NewName) && !string.IsNullOrWhiteSpace(NewProductCode);

    private void AddRecipe()
    {
        try
        {
            var recipe = new Recipe(NewName, NewProductCode);
            _repository.Add(recipe);
            Recipes.Add(recipe);

            NewName = "";
            NewProductCode = "";
            ErrorMessage = "";
        }
        catch (ArgumentException ex)
        {
            ErrorMessage = ex.Message;
        }
    }
}