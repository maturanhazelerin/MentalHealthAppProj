using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MentalHealthApp.Services;
using MentalHealthApp.Views;

namespace MentalHealthApp.ViewModels;

public partial class LoginViewModel : BaseViewModel
{
    private readonly IAuthService _authService;

    // ── Properties ─────────────────────────────────────────────────────────────

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(LoginCommand))]
    private bool isBusy;

    [ObservableProperty]
    private string email = string.Empty;

    [ObservableProperty]
    private string password = string.Empty;

    /// <summary>When true the password text is revealed in plain text.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PasswordToggleText))]
    private bool isPasswordVisible;

    /// <summary>Text shown on the reveal-password toggle button.</summary>
    public string PasswordToggleText => IsPasswordVisible ? "Hide" : "Show";

    // ── Constructor ────────────────────────────────────────────────────────────

    public LoginViewModel(IAuthService authService)
    {
        _authService = authService;
    }

    // ── Commands ───────────────────────────────────────────────────────────────

    [RelayCommand(CanExecute = nameof(CanLogin))]
    private async Task LoginAsync()
    {
        ErrorMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(Email))
        {
            ErrorMessage = "Please enter your email address.";
            return;
        }

        if (string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "Please enter your password.";
            return;
        }

        IsBusy = true;
        try
        {
            var result = await _authService.SignInAsync(Email.Trim(), Password);

            if (result.IsSuccess)
                await Shell.Current.GoToAsync("//main/home");
            else
                ErrorMessage = result.ErrorMessage ?? "Login failed.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private bool CanLogin() => !IsBusy;

    [RelayCommand]
    private void TogglePasswordVisibility() => IsPasswordVisible = !IsPasswordVisible;

    [RelayCommand]
    private async Task ForgotPasswordAsync()
    {
        await Shell.Current.GoToAsync(nameof(ResetPasswordPage));
    }
}


