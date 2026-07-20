using MentalHealthApp.Services;

namespace MentalHealthApp.Views;

public partial class ProfilePage : ContentPage
{
    private readonly IAuthService _authService;

    public ProfilePage(IAuthService authService)
    {
        InitializeComponent();
        _authService = authService;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        var session = _authService.CurrentSession;
        FullNameLabel.Text = string.IsNullOrWhiteSpace(session?.FullName) ? "—" : session.FullName;
        EmailLabel.Text    = string.IsNullOrWhiteSpace(session?.Email)    ? "—" : session.Email;
    }
}
