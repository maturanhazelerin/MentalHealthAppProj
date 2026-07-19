using MentalHealthApp.Models;
using Supabase;
using Supabase.Gotrue;
using Supabase.Gotrue.Exceptions;

namespace MentalHealthApp.Services;

/// <summary>
/// Implements <see cref="IAuthService"/> using the Supabase GoTrue auth client.
/// Receives the shared <see cref="Supabase.Client"/> singleton via dependency injection
/// so that <see cref="MoodDatabase"/> can reuse the same authenticated session.
/// </summary>
public class SupabaseAuthService : IAuthService
{
    private readonly Supabase.Client _client;
    private bool _forceLoggedOut = false;

    public UserSession? CurrentSession
    {
        get
        {
            if (_forceLoggedOut) return null;

            if (_client.Auth.CurrentSession != null)
            {
                return MapSession(_client.Auth.CurrentSession);
            }
            return null;
        }
    }

    public SupabaseAuthService(Supabase.Client client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<bool> DeleteAccountAsync()
    {
        var userId = _client.Auth.CurrentUser?.Id;
        if (!string.IsNullOrEmpty(userId))
        {
            try
            {
                // Delete user data client-side before deleting the auth account (uses current authenticated context)
                // This prevents foreign key constraints from blocking the deletion of the auth account.
                await _client.From<MentalHealthApp.Models.Trigger>().Where(x => x.UserId == userId).Delete();
                await _client.From<MentalHealthApp.Models.Strategy>().Where(x => x.UserId == userId).Delete();
                await _client.From<MentalHealthApp.Models.Contact>().Where(x => x.UserId == userId).Delete();
                await _client.From<MentalHealthApp.Models.MoodEntry>().Where(x => x.UserId == userId).Delete();
                await _client.From<MentalHealthApp.Models.JournalEntry>().Where(x => x.UserId == userId).Delete();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[Auth:DeleteAccount] Error clearing user data: {ex}");
            }
        }

        _forceLoggedOut = true;

        try
        {
            // Call the PostgreSQL security definer function to delete from auth.users (RLS takes care of data cascade deletion)
            await _client.Rpc("delete_user_account", null);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[Auth:DeleteAccount] RPC Error: {ex}");
        }

        try
        {
            // Call SignOut locally to clear state and trigger the SessionHandler.
            // If the server call fails because the user is already deleted, we swallow it.
            await _client.Auth.SignOut();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[Auth:DeleteAccount] SignOut network call failed as expected: {ex}");
        }

        return true;
    }

    private static UserSession MapSession(Supabase.Gotrue.Session session) =>
        new()
        {
            UserId      = session.User!.Id ?? string.Empty,
            Email       = session.User.Email ?? string.Empty,
            FullName    = GetUserFullName(session.User),
            AccessToken = session.AccessToken ?? string.Empty,
        };

    private static string? GetUserFullName(User user)
    {
        if (user.UserMetadata == null) return null;

        if (user.UserMetadata.TryGetValue("full_name", out var fullNameObj) && fullNameObj != null)
            return fullNameObj.ToString();

        if (user.UserMetadata.TryGetValue("display_name", out var displayNameObj) && displayNameObj != null)
            return displayNameObj.ToString();

        if (user.UserMetadata.TryGetValue("name", out var nameObj) && nameObj != null)
            return nameObj.ToString();

        return null;
    }




    /// <inheritdoc/>
    public async Task<AuthResult> SignInAsync(string email, string password)
    {
        try
        {
            var session = await _client.Auth.SignIn(email, password);

            if (session?.User is null)
                return AuthResult.Failure("Sign-in failed. Please check your credentials.");

            _forceLoggedOut = false;
            var userSession = MapSession(session);
            return AuthResult.Success(userSession);
        }
        catch (GotrueException ex)
        {
            System.Diagnostics.Debug.WriteLine($"[Auth:SignIn] GotrueException: {ex.Message}");
            return AuthResult.Failure(FriendlyGotrueError(ex));
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[Auth:SignIn] Exception: {ex}");
            return AuthResult.Failure(FriendlyGenericError(ex));
        }
    }

    /// <inheritdoc/>
    public async Task<AuthResult> SignUpAsync(string email, string password, string fullName)
    {
        try
        {
            var signUpOptions = new SignUpOptions
            {
                Data = new Dictionary<string, object>
                {
                    ["full_name"]    = fullName,
                    ["display_name"] = fullName,
                }
            };

            var session = await _client.Auth.SignUp(email, password, signUpOptions);

            if (session?.User is null)
                return AuthResult.Failure("Sign-up failed. The email may already be in use.");

            // When email confirmation is required Supabase returns a User but no AccessToken.
            if (string.IsNullOrEmpty(session.AccessToken))
                return AuthResult.Failure("Account created! Please check your email to confirm your account, then log in.");

            // Explicitly sign in to guarantee the current session is fully loaded into _client.Auth
            var signInSession = await _client.Auth.SignIn(email, password);
            _forceLoggedOut = false;
            var userSession = MapSession(signInSession ?? session);
            return AuthResult.Success(userSession);
        }
        catch (GotrueException ex)
        {
            System.Diagnostics.Debug.WriteLine($"[Auth:SignUp] GotrueException: {ex.Message}");
            return AuthResult.Failure(FriendlyGotrueError(ex));
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[Auth:SignUp] Exception: {ex}");
            return AuthResult.Failure(FriendlyGenericError(ex));
        }
    }

    public async Task SignOutAsync()
    {
        _forceLoggedOut = true;
        try
        {
            // SignOut() revokes the token server-side and clears the GoTrue session cache.
            // _forceLoggedOut ensures CurrentSession returns null even if the network call fails.
            await _client.Auth.SignOut();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[Auth:SignOut] SignOut network call error: {ex}");
        }
    }

    /// <inheritdoc/>
    public async Task<AuthResult> SendPasswordResetEmailAsync(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return AuthResult.Failure("Please enter your email address.");

        try
        {
            await _client.Auth.ResetPasswordForEmail(email.Trim());
            return AuthResult.Success(null);
        }
        catch (GotrueException ex)
        {
            System.Diagnostics.Debug.WriteLine($"[Auth:ResetPassword] GotrueException: {ex.Message}");
            return AuthResult.Failure(FriendlyGotrueError(ex));
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[Auth:ResetPassword] Exception: {ex}");
            return AuthResult.Failure(FriendlyGenericError(ex));
        }
    }

    /// <inheritdoc/>
    public async Task<AuthResult> UpdatePasswordAsync(string newPassword)
    {
        if (string.IsNullOrWhiteSpace(newPassword))
            return AuthResult.Failure("Please enter a new password.");

        try
        {
            var updated = await _client.Auth.Update(new UserAttributes { Password = newPassword });

            if (updated is null)
                return AuthResult.Failure("Password update failed. Please try again.");

            _forceLoggedOut = false;
            return AuthResult.Success(MapSession(_client.Auth.CurrentSession!));
        }
        catch (GotrueException ex)
        {
            System.Diagnostics.Debug.WriteLine($"[Auth:UpdatePassword] GotrueException: {ex.Message}");
            return AuthResult.Failure(FriendlyGotrueError(ex));
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[Auth:UpdatePassword] Exception: {ex}");
            return AuthResult.Failure(FriendlyGenericError(ex));
        }
    }

    // ── helpers ────────────────────────────────────────────────────────────────

    private static string FriendlyGotrueError(GotrueException ex)
    {
        var msg = ex.Message ?? string.Empty;

        if (msg.Contains("Invalid login credentials", StringComparison.OrdinalIgnoreCase))
            return "Incorrect email or password.";

        if (msg.Contains("Email not confirmed", StringComparison.OrdinalIgnoreCase))
            return "Please confirm your email address before logging in.";

        if (msg.Contains("User already registered", StringComparison.OrdinalIgnoreCase) ||
            msg.Contains("already registered",      StringComparison.OrdinalIgnoreCase))
            return "An account with this email already exists. Try logging in instead.";

        if (msg.Contains("Password should be at least", StringComparison.OrdinalIgnoreCase) ||
            msg.Contains("password is too short",       StringComparison.OrdinalIgnoreCase))
            return "Password is too short. Please use at least 6 characters.";

        if (msg.Contains("Unable to validate email", StringComparison.OrdinalIgnoreCase) ||
            msg.Contains("invalid email",            StringComparison.OrdinalIgnoreCase))
            return "Please enter a valid email address.";

        if (msg.Contains("Signup is disabled", StringComparison.OrdinalIgnoreCase))
            return "New sign-ups are currently disabled. Please contact support.";

        if (msg.Contains("Email rate limit exceeded", StringComparison.OrdinalIgnoreCase))
            return "Too many attempts. Please wait a moment before trying again.";

        // Surface the raw Supabase message — it is usually human-readable.
        return string.IsNullOrWhiteSpace(msg)
            ? "Authentication failed. Please try again."
            : msg;
    }

    private static string FriendlyGenericError(Exception ex)
    {
        if (ex is HttpRequestException ||
            ex.Message.Contains("network",     StringComparison.OrdinalIgnoreCase) ||
            ex.Message.Contains("connection",  StringComparison.OrdinalIgnoreCase))
            return "Network error. Please check your internet connection and try again.";

        return $"Unexpected error: {ex.Message}";
    }
}
