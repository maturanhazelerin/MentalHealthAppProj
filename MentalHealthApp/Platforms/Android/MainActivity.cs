using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using Plugin.LocalNotification;

namespace MentalHealthApp
{
    [Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true,
        LaunchMode = LaunchMode.SingleTop,
        ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation |
                               ConfigChanges.UiMode | ConfigChanges.ScreenLayout |
                               ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
    public class MainActivity : MauiAppCompatActivity
    {
        protected override void OnCreate(Bundle? savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            LocalNotificationCenter.NotifyNotificationTapped(Intent);
            // Handle deep link if the app was cold-started from the email link
            HandleIntent(Intent);
        }

        protected override void OnNewIntent(Intent? intent)
        {
            base.OnNewIntent(intent);
            LocalNotificationCenter.NotifyNotificationTapped(intent);
            // Handle deep link if the app was already running (SingleTop)
            HandleIntent(intent);
        }

        private static void HandleIntent(Intent? intent)
        {
            if (intent?.Action != Intent.ActionView) return;
            var uriString = intent.DataString;
            if (!string.IsNullOrEmpty(uriString))
                App.HandleAuthDeepLink(new Uri(uriString));
        }
    }
}
