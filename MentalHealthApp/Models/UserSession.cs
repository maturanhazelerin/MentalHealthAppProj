namespace MentalHealthApp.Models;

/// <summary>
/// Represents the result of an authentication attempt.
/// </summary>
public class AuthResult
{
    public bool IsSuccess { get; init; }
    public string? ErrorMessage { get; init; }
    public UserSession? Session { get; init; }

    public static AuthResult Success(UserSession session) =>
        new() { IsSuccess = true, Session = session };

    public static AuthResult Failure(string error) =>
        new() { IsSuccess = false, ErrorMessage = error };
}

/// <summary>
/// Lightweight representation of a logged-in user's session.
/// </summary>
public class UserSession
{
    public string UserId { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string? FullName { get; init; }
    public string AccessToken { get; init; } = string.Empty;
}
