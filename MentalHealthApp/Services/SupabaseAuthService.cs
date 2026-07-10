using MentalHealthApp.Models;
using Supabase;
using Supabase.Gotrue;
using Supabase.Gotrue.Exceptions;

namespace MentalHealthApp.Services;

/// <summary>
/// Implements <see cref="IAuthService"/> using the Supabase GoTrue auth client directly.
/// We do NOT call InitializeAsync() on the full Supabase.Client because that triggers
/// a PostgREST schema-fetch request (PGRST125) unrelated to authentication.
/// </summary>
public class SupabaseAuthService : IAuthService
{
    private readonly Supabase.Client _client;

    public UserSession? CurrentSession { get; private set; }

    public SupabaseAuthService()
    {
        var options = new SupabaseOptions
        {
            AutoRefreshToken    = true,
            AutoConnectRealtime = false,
            // Skip PostgREST / Realtime initialisation — we only need Auth.
        };

        _client = new Supabase.Client(SupabaseConfig.Url, SupabaseConfig.AnonKey, options);
        // ⚠️  Do NOT call _client.InitializeAsync() here.
        //     That method fetches the PostgREST schema and causes PGRST125 when
        //     the client hasn't been configured for database access.
    }

    /// <inheritdoc/>
    public async Task<AuthResult> SignInAsync(string email, string password)
    {
        try
        {
            var session = await _client.Auth.SignIn(email, password);

            if (session?.User is null)
                return AuthResult.Failure("Sign-in failed. Please check your credentials.");

            CurrentSession = MapSession(session);
            return AuthResult.Success(CurrentSession);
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

            CurrentSession = MapSession(session);
            return AuthResult.Success(CurrentSession);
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

    /// <inheritdoc/>
    public async Task SignOutAsync()
    {
        await _client.Auth.SignOut();
        CurrentSession = null;
    }

    // ── helpers ────────────────────────────────────────────────────────────────

    private static UserSession MapSession(Supabase.Gotrue.Session session) =>
        new()
        {
            UserId      = session.User!.Id ?? string.Empty,
            Email       = session.User.Email ?? string.Empty,
            FullName    = session.User.UserMetadata?.TryGetValue("full_name", out var name) == true
                            ? name?.ToString()
                            : null,
            AccessToken = session.AccessToken ?? string.Empty,
        };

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
