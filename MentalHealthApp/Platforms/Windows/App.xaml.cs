using Microsoft.UI.Xaml;
using Microsoft.Windows.AppLifecycle;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace MentalHealthApp.WinUI
{
    /// <summary>
    /// Provides application-specific behavior to supplement the default Application class.
    /// </summary>
    public partial class App : MauiWinUIApplication
    {
        /// <summary>
        /// Initializes the singleton application object.  This is the first line of authored code
        /// executed, and as such is the logical equivalent of main() or WinMain().
        /// </summary>
        public App()
        {
            this.InitializeComponent();
        }

        protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();

        protected override void OnLaunched(LaunchActivatedEventArgs args)
        {
            // ── Single-instance enforcement ────────────────────────────────────────
            // When Windows activates the app via a protocol deep link it may spin up
            // a brand-new process.  We prevent a second window from appearing by:
            //   1. Registering this process as the primary instance.
            //   2. If a primary instance already exists, redirect the activation to it
            //      and immediately exit this new (secondary) process.
            var mainInstance = AppInstance.FindOrRegisterForKey("main");

            if (!mainInstance.IsCurrent)
            {
                // Forward the activation (including the deep-link URI) to the primary
                // instance and kill this secondary process immediately.
                var currentActivation = AppInstance.GetCurrent().GetActivatedEventArgs();
                mainInstance.RedirectActivationToAsync(currentActivation).AsTask().Wait();
                System.Diagnostics.Process.GetCurrentProcess().Kill();
                return;
            }

            // Subscribe so that future activations (e.g. clicking the link while the
            // app is already open) are handled in THIS process.
            mainInstance.Activated += OnInstanceActivated;

            base.OnLaunched(args);

            // Handle a protocol activation that started this process (first launch
            // after clicking a link when the app was not yet running).
            var activatedArgs = AppInstance.GetCurrent().GetActivatedEventArgs();
            HandleActivation(activatedArgs);
        }

        /// <summary>
        /// Called on the primary instance when a secondary launch redirects its
        /// activation here (i.e. the user clicks the link while the app is open).
        /// </summary>
        private void OnInstanceActivated(object? sender, AppActivationArguments args)
        {
            // The Activated event fires on a background thread; marshal to the UI thread.
            Microsoft.Maui.ApplicationModel.MainThread.BeginInvokeOnMainThread(() =>
            {
                HandleActivation(args);
            });
        }

        private static void HandleActivation(AppActivationArguments? args)
        {
            if (args?.Kind == ExtendedActivationKind.Protocol &&
                args.Data is Windows.ApplicationModel.Activation.IProtocolActivatedEventArgs protocolArgs)
            {
                MentalHealthApp.App.HandleAuthDeepLink(protocolArgs.Uri);
            }
        }
    }
}
