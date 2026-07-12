using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MentalHealthApp.Services;

namespace MentalHealthApp.ViewModels;

public partial class SignUpViewModel : BaseViewModel
{
    private readonly IAuthService _authService;

    // ── Properties ─────────────────────────────────────────────────────────────

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SignUpCommand))]
    private bool isBusy;

    [ObservableProperty]
    private string fullName = string.Empty;

    [ObservableProperty]
    private string email = string.Empty;

    [ObservableProperty]
    private string password = string.Empty;

    [ObservableProperty]
    private string confirmPassword = string.Empty;

    /// <summary>When true the password field shows plain text.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PasswordToggleText))]
    private bool isPasswordVisible;

    /// <summary>When true the confirm-password field shows plain text.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ConfirmPasswordToggleText))]
    private bool isConfirmPasswordVisible;

    public string PasswordToggleText        => IsPasswordVisible        ? "Hide" : "Show";
    public string ConfirmPasswordToggleText => IsConfirmPasswordVisible  ? "Hide" : "Show";

    // ── Constructor ────────────────────────────────────────────────────────────

    public SignUpViewModel(IAuthService authService)
    {
        _authService = authService;
    }

    // ── Commands ───────────────────────────────────────────────────────────────

    [RelayCommand(CanExecute = nameof(CanSignUp))]
    private async Task SignUpAsync()
    {
        ErrorMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(FullName))
        {
            ErrorMessage = "Please enter your full name.";
            return;
        }

        if (string.IsNullOrWhiteSpace(Email))
        {
            ErrorMessage = "Please enter your email address.";
            return;
        }

        if (string.IsNullOrWhiteSpace(Password) || Password.Length < 6)
        {
            ErrorMessage = "Password must be at least 6 characters.";
            return;
        }

        if (Password != ConfirmPassword)
        {
            ErrorMessage = "Passwords do not match.";
            return;
        }

        IsBusy = true;
        try
        {
            var result = await _authService.SignUpAsync(Email.Trim(), Password, FullName.Trim());

            if (result.IsSuccess)
                await Shell.Current.GoToAsync("//main/home");
            else
                ErrorMessage = result.ErrorMessage ?? "Sign-up failed.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private bool CanSignUp() => !IsBusy;

    [RelayCommand]
    private void TogglePasswordVisibility() => IsPasswordVisible = !IsPasswordVisible;

    [RelayCommand]
    private void ToggleConfirmPasswordVisibility() => IsConfirmPasswordVisible = !IsConfirmPasswordVisible;
}
