using MentalHealthApp.Views;

namespace MentalHealthApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Auth pages are navigated to as modal/stack pages (not in the TabBar)
        Routing.RegisterRoute(nameof(LoginPage),    typeof(LoginPage));
        Routing.RegisterRoute(nameof(SignUpPage),   typeof(SignUpPage));
        Routing.RegisterRoute(nameof(InsightsPage), typeof(InsightsPage));
        Routing.RegisterRoute(nameof(ResetPasswordPage), typeof(ResetPasswordPage));
        Routing.RegisterRoute(nameof(SetNewPasswordPage), typeof(SetNewPasswordPage));
    }
}