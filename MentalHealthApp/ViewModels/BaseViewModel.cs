using CommunityToolkit.Mvvm.ComponentModel;

namespace MentalHealthApp.ViewModels;

/// <summary>
/// Shared base for all ViewModels. Provides ErrorMessage / HasError plumbing.
/// IsBusy and command CanExecute are defined per-ViewModel so the toolkit
/// can wire NotifyCanExecuteChangedFor correctly via source generation.
/// </summary>
public abstract partial class BaseViewModel : ObservableObject
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasError))]
    private string errorMessage = string.Empty;

    public bool HasError => !string.IsNullOrEmpty(ErrorMessage);
}
