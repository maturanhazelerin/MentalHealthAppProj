using MentalHealthApp.Models;

namespace MentalHealthApp.Services;

/// <summary>
/// Contract for authentication operations.
/// </summary>
public interface IAuthService
{
    /// <summary>Signs in an existing user with email and password.</summary>
    Task<AuthResult> SignInAsync(string email, string password);

    /// <summary>Registers a new user with email and password.</summary>
    Task<AuthResult> SignUpAsync(string email, string password, string fullName);

    /// <summary>Signs out the currently authenticated user.</summary>
    Task SignOutAsync();

    /// <summary>Permanently deletes the current user account and wipes their data.</summary>
    Task<bool> DeleteAccountAsync();

    /// <summary>Gets the currently cached session, or null if not signed in.</summary>
    UserSession? CurrentSession { get; }
}


