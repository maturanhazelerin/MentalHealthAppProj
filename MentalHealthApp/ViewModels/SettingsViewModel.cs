using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MentalHealthApp.Services;

namespace MentalHealthApp.ViewModels;

public partial class SettingsViewModel : BaseViewModel
{
    private readonly IAuthService _authService;

    [ObservableProperty]
    private bool isBusy;

    public SettingsViewModel(IAuthService authService)
    {
        _authService = authService;
    }

    [RelayCommand]
    private async Task LogoutAsync()
    {
        IsBusy = true;
        try
        {
            await _authService.SignOutAsync();
            await Shell.Current.GoToAsync("//welcome");
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Logout failed: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task DeleteAccountAsync()
    {
        IsBusy = true;
        try
        {
            var success = await _authService.DeleteAccountAsync();
            if (success)
            {
                await Shell.Current.GoToAsync("//welcome");
            }
            else
            {
                ErrorMessage = "Could not delete user account.";
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Delete account failed: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
