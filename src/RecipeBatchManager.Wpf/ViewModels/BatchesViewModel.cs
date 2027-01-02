using System.Collections.ObjectModel;
using RecipeBatchManager.Core.Batches;
using RecipeBatchManager.Core.Recipes;

namespace RecipeBatchManager.Wpf.ViewModels;

/// <summary>
/// Everything the batch screen shows and does: pick a recipe, run a batch, watch live values.
/// </summary>
public class BatchesViewModel : ViewModelBase
{
    private readonly IRecipeRepository _recipes;
    private readonly IMixingStation _station;
    private Recipe? _selectedRecipe;
    private int _batchCounter;
    public RelayCommand CreateBatchCommand { get; }
    public RelayCommand StartBatchCommand { get; }
    public RelayCommand AbortBatchCommand { get; }
    public BatchesViewModel(IRecipeRepository recipes, IMixingStation station)
    {
        _recipes = recipes;
        _station = station;
        CreateBatchCommand = new RelayCommand(CreateBatch, CanCreateBatch);
        StartBatchCommand = new RelayCommand(StartBatch, CanStartBatch);
        AbortBatchCommand = new RelayCommand(AbortBatch, CanAbortBatch);
        RefreshRunnableRecipes();
    }

    // Recipes that have a released version, so a batch can run with them.
    public ObservableCollection<Recipe> RunnableRecipes { get; } = new();

    public Recipe? SelectedRecipe
    {
        get => _selectedRecipe;
        set
        {
            _selectedRecipe = value;
            OnPropertyChanged(nameof(SelectedRecipe));
            CreateBatchCommand.RaiseCanExecuteChanged();
        }
    }

    private Batch? _currentBatch;

    // The batch on the station right now, or null before the first one is created.
    public Batch? CurrentBatch
    {
        get => _currentBatch;
        private set
        {
            _currentBatch = value;
            OnPropertyChanged(nameof(CurrentBatch));
        }
    }

    public string CurrentBatchNumber => CurrentBatch?.BatchNumber ?? "–";

    public string CurrentBatchStatus => CurrentBatch?.Status.ToString() ?? "–";

    // Live values: read straight from the station, never copied.
    public MixingPhase Phase => _station.Phase;

    public decimal CurrentTemperature => _station.CurrentTemperature;

    public int RemainingMixingMinutes => _station.RemainingMixingMinutes;

    private void RefreshLiveValues()
    {
        OnPropertyChanged(nameof(CurrentBatchNumber));
        OnPropertyChanged(nameof(CurrentBatchStatus));
        OnPropertyChanged(nameof(Phase));
        OnPropertyChanged(nameof(CurrentTemperature));
        OnPropertyChanged(nameof(RemainingMixingMinutes));
    }

    public void RefreshRunnableRecipes()
    {
        RunnableRecipes.Clear();

        foreach (var recipe in _recipes.GetAll())
        {
            if (recipe.ReleasedVersion is not null)
            {
                RunnableRecipes.Add(recipe);
            }
        }
    }

    // Only one batch at a time may be on the station.
    private bool IsBatchActive() =>
        CurrentBatch is not null &&
        (CurrentBatch.Status == BatchStatus.Created || CurrentBatch.Status == BatchStatus.Running);

    private bool CanCreateBatch() => SelectedRecipe is not null && !IsBatchActive();

    private void CreateBatch()
    {
        var version = SelectedRecipe?.ReleasedVersion;
        if (version is null)
        {
            return;
        }

        _batchCounter++;
        CurrentBatch = new Batch($"B-{_batchCounter:D4}", version);

        AfterBatchChange();
    }

    private string _abortReason = "";

    public string AbortReason
    {
        get => _abortReason;
        set
        {
            _abortReason = value;
            OnPropertyChanged(nameof(AbortReason));
            AbortBatchCommand.RaiseCanExecuteChanged();
        }
    }

    private bool CanStartBatch() => CurrentBatch?.Status == BatchStatus.Created;

    private bool CanAbortBatch() =>
        CurrentBatch?.Status == BatchStatus.Running && !string.IsNullOrWhiteSpace(AbortReason);

    private void StartBatch()
    {
        if (CurrentBatch is null)
        {
            return;
        }

        _station.Start(CurrentBatch.RecipeVersion);
        CurrentBatch.Start();
        AfterBatchChange();
    }

    private void AbortBatch()
    {
        if (CurrentBatch is null)
        {
            return;
        }

        _station.Stop();
        CurrentBatch.Abort(AbortReason);
        AbortReason = "";
        AfterBatchChange();
    }

    // After every change to the batch: refresh the values and all three buttons.
    private void AfterBatchChange()
    {
        RefreshLiveValues();
        CreateBatchCommand.RaiseCanExecuteChanged();
        StartBatchCommand.RaiseCanExecuteChanged();
        AbortBatchCommand.RaiseCanExecuteChanged();
    }

    // One heartbeat: called once per second by the timer in the app, or directly by tests.
    public void UpdateStation()
    {
        if (CurrentBatch is null || CurrentBatch.Status != BatchStatus.Running)
        {
            return;
        }

        _station.Update();

        if (_station.Phase == MixingPhase.Done)
        {
            CurrentBatch.Complete();
            AfterBatchChange();
            return;
        }

        RefreshLiveValues();
    }

}