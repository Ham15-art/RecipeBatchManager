using System.ComponentModel;

namespace RecipeBatchManager.Wpf.ViewModels;

/// <summary>
/// Base class for all view models: lets them announce property changes to the UI.
/// </summary>
public abstract class ViewModelBase : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}