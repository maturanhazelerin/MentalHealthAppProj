using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MentalHealthApp.Services;

namespace MentalHealthApp.ViewModels;

public partial class ResetPasswordViewModel : BaseViewModel
{
    private readonly IAuthService _authService;

    // ── Properties ─────────────────────────────────────────────────────────────

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SendResetLinkCommand))]
    private bool isBusy;

    [ObservableProperty]
    private string email = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasSuccess))]
    private string successMessage = string.Empty;

    /// <summary>True when a non-empty success message is available.</summary>
    public bool HasSuccess => !string.IsNullOrEmpty(SuccessMessage);

    // ── Constructor ────────────────────────────────────────────────────────────

    public ResetPasswordViewModel(IAuthService authService)
    {
        _authService = authService;
    }

    // ── Commands ───────────────────────────────────────────────────────────────

    [RelayCommand(CanExecute = nameof(CanSend))]
    private async Task SendResetLinkAsync()
    {
        ErrorMessage    = string.Empty;
        SuccessMessage  = string.Empty;

        if (string.IsNullOrWhiteSpace(Email))
        {
            ErrorMessage = "Please enter your email address.";
            return;
        }

        IsBusy = true;
        try
        {
            var result = await _authService.SendPasswordResetEmailAsync(Email.Trim());

            if (result.IsSuccess)
                SuccessMessage = "Reset link sent! Check your inbox and follow the link to reset your password.";
            else
                ErrorMessage = result.ErrorMessage ?? "Something went wrong. Please try again.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private bool CanSend() => !IsBusy;
}
