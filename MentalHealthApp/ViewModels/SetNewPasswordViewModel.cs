using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MentalHealthApp.Services;

namespace MentalHealthApp.ViewModels;

public partial class SetNewPasswordViewModel : BaseViewModel
{
    private readonly IAuthService _authService;

    // ── Properties ─────────────────────────────────────────────────────────────

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ConfirmNewPasswordCommand))]
    private bool isBusy;

    [ObservableProperty]
    private string newPassword = string.Empty;

    [ObservableProperty]
    private string confirmPassword = string.Empty;

    /// <summary>When true the password text is revealed in plain text.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PasswordToggleText))]
    private bool isPasswordVisible;

    /// <summary>Text shown on the reveal-password toggle button.</summary>
    public string PasswordToggleText => IsPasswordVisible ? "Hide" : "Show";

    // ── Constructor ────────────────────────────────────────────────────────────

    public SetNewPasswordViewModel(IAuthService authService)
    {
        _authService = authService;
    }

    // ── Commands ───────────────────────────────────────────────────────────────

    [RelayCommand(CanExecute = nameof(CanConfirm))]
    private async Task ConfirmNewPasswordAsync()
    {
        ErrorMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(NewPassword))
        {
            ErrorMessage = "Please enter a new password.";
            return;
        }

        if (NewPassword.Length < 6)
        {
            ErrorMessage = "Password must be at least 6 characters.";
            return;
        }

        if (NewPassword != ConfirmPassword)
        {
            ErrorMessage = "Passwords do not match.";
            return;
        }

        IsBusy = true;
        try
        {
            var result = await _authService.UpdatePasswordAsync(NewPassword);

            if (result.IsSuccess)
            {
                // Password updated — navigate to the main app.
                await Shell.Current.GoToAsync("//main/home");
            }
            else
            {
                ErrorMessage = result.ErrorMessage ?? "Password update failed. Please try again.";
            }
        }
        finally
        {
            IsBusy = false;
        }
    }

    private bool CanConfirm() => !IsBusy;

    [RelayCommand]
    private void TogglePasswordVisibility() => IsPasswordVisible = !IsPasswordVisible;
}
