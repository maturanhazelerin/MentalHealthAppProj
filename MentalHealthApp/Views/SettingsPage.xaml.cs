using MentalHealthApp.ViewModels;

namespace MentalHealthApp.Views;

public partial class SettingsPage : ContentPage
{
    private readonly SettingsViewModel _viewModel;

    public SettingsPage(SettingsViewModel viewModel)
    {
        InitializeComponent();
        _viewModel     = viewModel;
        BindingContext = _viewModel;
    }

    // Delete Account
    private async void DeleteAccountClicked(object sender, EventArgs e)
    {
        bool answer = await DisplayAlert(
            "Delete Account",
            "Are you absolutely sure you want to permanently delete your account? This will wipe your profile and all logs (moods and journal entries). This action cannot be undone.",
            "Delete Permanently",
            "Cancel");

        if (answer)
        {
            await _viewModel.DeleteAccountCommand.ExecuteAsync(null);
        }
    }

    // Logout
    private async void LogoutClicked(object sender, EventArgs e)
    {
        bool answer = await DisplayAlert(
            "Logout",
            "Are you sure you want to logout?",
            "Yes",
            "Cancel");

        if (answer)
        {
            await _viewModel.LogoutCommand.ExecuteAsync(null);
        }
    }
}