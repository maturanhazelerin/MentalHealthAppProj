using MentalHealthApp.Services;

namespace MentalHealthApp.Views;

public partial class WelcomePage : ContentPage
{
    private readonly IAuthService _authService;

    public WelcomePage(IAuthService authService)
    {
        InitializeComponent();
        _authService = authService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // If a session was restored from SecureStorage, skip welcome flow and go straight to app
        if (_authService.CurrentSession != null)
        {
            await Shell.Current.GoToAsync("//main");
        }
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(LoginPage));
    }

    private async void OnSignUpClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(SignUpPage));
    }
}