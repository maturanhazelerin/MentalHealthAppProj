namespace MentalHealthApp.Views;

public partial class SettingsPage : ContentPage
{
    public SettingsPage()
    {
        InitializeComponent();
    }


    // Delete Account
    private async void DeleteAccountClicked(object sender, EventArgs e)
    {
        bool answer = await DisplayAlert(
            "Delete Account",
            "Are you sure you want to delete your account?",
            "Delete",
            "Cancel");

        if (answer)
        {
            await DisplayAlert(
                "Account Deleted",
                "Your account deletion request has been submitted.",
                "OK");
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
            await DisplayAlert(
                "Logged Out",
                "You have been logged out.",
                "OK");
        }
    }
}