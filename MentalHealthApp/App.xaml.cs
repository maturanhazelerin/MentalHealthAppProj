using MentalHealthApp.Services;

namespace MentalHealthApp
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            MainPage = new AppShell();
        }

        /// <summary>
        /// Called by all platform entry points when the app is opened via the
        /// <c>mentalhealthapp://auth</c> deep link from the Supabase confirmation email.
        ///
        /// Supabase redirects to:
        ///   mentalhealthapp://auth/callback#access_token=...&amp;refresh_token=...&amp;type=signup
        ///
        /// We extract the tokens from the URL fragment and navigate to the main app.
        /// </summary>
        public static void HandleAuthDeepLink(Uri uri)
        {
            System.Diagnostics.Debug.WriteLine($"[DeepLink] Received: {uri}");

            try
            {
                // The tokens live in the fragment (#) portion of the URI.
                // Uri.Fragment includes the leading '#', so we strip it.
                var fragment = uri.Fragment?.TrimStart('#') ?? string.Empty;
                var query    = uri.Query?.TrimStart('?') ?? string.Empty;

                // Combine fragment and query so we handle both implicit and PKCE flows.
                var combined = string.IsNullOrEmpty(fragment) ? query : fragment;
                var parts    = combined.Split('&', StringSplitOptions.RemoveEmptyEntries);

                var dict = parts
                    .Select(p => p.Split('=', 2))
                    .Where(kv => kv.Length == 2)
                    .ToDictionary(kv => kv[0], kv => Uri.UnescapeDataString(kv[1]));

                var type        = dict.GetValueOrDefault("type", string.Empty);
                var accessToken = dict.GetValueOrDefault("access_token", string.Empty);

                System.Diagnostics.Debug.WriteLine($"[DeepLink] type={type}, hasToken={!string.IsNullOrEmpty(accessToken)}");

                // Navigate to the main app on the UI thread.
                // Whether it's a signup confirmation or a magic-link login,
                // a valid access_token means the user is authenticated.
                 if (!string.IsNullOrEmpty(accessToken))
                 {
                     MainThread.BeginInvokeOnMainThread(async () =>
                     {
                         await Shell.Current.GoToAsync("//main/home");
                     });
                 }
                else
                {
                    // Token not in URL — email confirmation only verified server-side.
                    // Direct user to log in manually.
                    MainThread.BeginInvokeOnMainThread(async () =>
                    {
                        await Shell.Current.DisplayAlert(
                            "Email Confirmed ✓",
                            "Your email has been confirmed. Please log in to continue.",
                            "OK");
                        await Shell.Current.GoToAsync("//welcome");
                    });
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[DeepLink] Error: {ex}");
            }
        }
    }
}
