using Microsoft.Extensions.Logging;
using MentalHealthApp.Services;
using MentalHealthApp.ViewModels;
using MentalHealthApp.Views;
using Supabase;
using Plugin.LocalNotification;

namespace MentalHealthApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseLocalNotification()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // ── Supabase Client (singleton — shared by Auth & Database) ──────────
            builder.Services.AddSingleton<Supabase.Client>(_ =>
            {
                var options = new SupabaseOptions
                {
                    AutoRefreshToken    = true,
                    AutoConnectRealtime = false
                };
                return new Supabase.Client(SupabaseConfig.Url, SupabaseConfig.AnonKey, options);
            });

            // ── Services ────────────────────────────────────────────────────────
            builder.Services.AddSingleton<IAuthService, SupabaseAuthService>();
            builder.Services.AddSingleton<MoodDatabase>();
            builder.Services.AddSingleton<JournalDatabase>();
            builder.Services.AddSingleton<CrisisPlanDatabaseService>();

            // ── ViewModels ──────────────────────────────────────────────────────
            builder.Services.AddTransient<LoginViewModel>();
            builder.Services.AddTransient<SignUpViewModel>();
            builder.Services.AddTransient<HomeViewModel>();
            builder.Services.AddTransient<CalendarViewModel>();
            builder.Services.AddTransient<InsightsViewModel>();
            builder.Services.AddTransient<JournalViewModel>();
            builder.Services.AddTransient<SettingsViewModel>();
            builder.Services.AddTransient<ResetPasswordViewModel>();
            builder.Services.AddTransient<SetNewPasswordViewModel>();

            // ── Views ───────────────────────────────────────────────────────────
            builder.Services.AddTransient<WelcomePage>();
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<SignUpPage>();
            builder.Services.AddTransient<HomePage>();
            builder.Services.AddTransient<CalendarPage>();
            builder.Services.AddTransient<InsightsPage>();
            builder.Services.AddTransient<JournalPage>();
            builder.Services.AddTransient<SettingsPage>();
            builder.Services.AddTransient<CrisisPlanPage>();
            builder.Services.AddTransient<ResetPasswordPage>();
            builder.Services.AddTransient<SetNewPasswordPage>();
            builder.Services.AddTransient<ProfilePage>();




#if DEBUG
            builder.Logging.AddDebug();
#endif

            var app = builder.Build();

            // ── Initialize Supabase (wires auth session into PostgREST headers) ──
            // Must be called once before any From<T>() query is made.
            // AutoConnectRealtime = false so no websocket is opened.
            var supabaseClient = app.Services.GetRequiredService<Supabase.Client>();
            supabaseClient.InitializeAsync().GetAwaiter().GetResult();

            return app;

        }
    }
}

