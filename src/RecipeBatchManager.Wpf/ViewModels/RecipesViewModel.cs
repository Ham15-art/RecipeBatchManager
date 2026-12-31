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
    private Recipe? _selectedRecipe;                                      // NEW

    public RecipesViewModel(IRecipeRepository repository)
    {
        _repository = repository;
        Recipes = new ObservableCollection<Recipe>(_repository.GetAll());
        AddRecipeCommand = new RelayCommand(AddRecipe, CanAddRecipe);
        CreateVersionCommand = new RelayCommand(CreateVersion, CanCreateVersion);   // NEW
        ReleaseDraftCommand = new RelayCommand(ReleaseDraft, CanReleaseDraft);      // NEW
        SaveParametersCommand = new RelayCommand(SaveParameters, CanSaveParameters);
    }

    public ObservableCollection<Recipe> Recipes { get; }
    public ObservableCollection<RecipeVersion> SelectedVersions { get; } = new();   // NEW

    public RelayCommand AddRecipeCommand { get; }
    public RelayCommand CreateVersionCommand { get; }                     // NEW
    public RelayCommand ReleaseDraftCommand { get; }                      // NEW
    public RelayCommand SaveParametersCommand { get; }

    // NEW: which recipe is highlighted in the table
    public Recipe? SelectedRecipe
    {
        get => _selectedRecipe;
        set
        {
            _selectedRecipe = value;
            OnPropertyChanged(nameof(SelectedRecipe));
            RefreshVersions();
        }
    }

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
    private decimal _draftTargetTemperature;
    public decimal DraftTargetTemperature
    {
        get => _draftTargetTemperature;
        set
        {
            _draftTargetTemperature = value;
            OnPropertyChanged(nameof(DraftTargetTemperature));
        }
    }

    private int _draftMixingTimeMinutes;
    public int DraftMixingTimeMinutes
    {
        get => _draftMixingTimeMinutes;
        set
        {
            _draftMixingTimeMinutes = value;
            OnPropertyChanged(nameof(DraftMixingTimeMinutes));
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

    // --- Add recipe (unchanged) ---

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
        catch (InvalidOperationException ex)
        {
            ErrorMessage = ex.Message;
        }
    }

    // --- NEW: versions ---

    private bool HasDraft() => SelectedRecipe?.DraftVersion is not null;

    private bool CanCreateVersion() => SelectedRecipe != null && !HasDraft();

    private bool CanReleaseDraft() => HasDraft();

    private void CreateVersion()
    {
        if (SelectedRecipe == null)
        {
            return;
        }

        try
        {
            SelectedRecipe.CreateNewVersion();
            _repository.Save(SelectedRecipe);
            ErrorMessage = "";
        }
        catch (InvalidOperationException ex)
        {
            ErrorMessage = ex.Message;
        }

        RefreshVersions();
    }

    private void ReleaseDraft()
    {
        if (SelectedRecipe == null)
        {
            return;
        }

        try
        {
            SelectedRecipe.ReleaseDraft();
            _repository.Save(SelectedRecipe);
            ErrorMessage = "";
        }
        catch (InvalidOperationException ex)
        {
            ErrorMessage = ex.Message;
        }

        RefreshVersions();
    }
    private bool CanSaveParameters() => HasDraft();
    private void SaveParameters()
    {
        if (SelectedRecipe is null)
        {
            return;
        }

        try
        {
            SelectedRecipe.SetDraftParameters(DraftTargetTemperature, DraftMixingTimeMinutes);
            _repository.Save(SelectedRecipe);
            ErrorMessage = "";
        }
        catch (ArgumentOutOfRangeException ex)
        {
            ErrorMessage = ex.Message;
        }
        catch (InvalidOperationException ex)
        {
            ErrorMessage = ex.Message;
        }

        RefreshVersions();
    }
    private void RefreshVersions()
    {
        SelectedVersions.Clear();
        SaveParametersCommand.RaiseCanExecuteChanged();

        if (SelectedRecipe != null)
        {
            foreach (var version in SelectedRecipe.Versions)
            {
                SelectedVersions.Add(version);
            }
        }

        CreateVersionCommand.RaiseCanExecuteChanged();
        ReleaseDraftCommand.RaiseCanExecuteChanged();

        // Show the draft's values; without a draft, show what the released version runs with.
        var shown = SelectedRecipe?.DraftVersion ?? SelectedRecipe?.ReleasedVersion;
        DraftTargetTemperature = shown?.TargetTemperature ?? MixingStationLimits.DefaultTargetTemperature;
        DraftMixingTimeMinutes = shown?.MixingTimeMinutes ?? MixingStationLimits.DefaultMixingTimeMinutes;
    }
}