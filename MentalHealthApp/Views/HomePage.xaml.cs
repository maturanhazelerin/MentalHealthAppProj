using MentalHealthApp.Views;

namespace MentalHealthApp.Views;

public partial class HomePage : ContentPage
{
    public HomePage()
    {
        InitializeComponent();
    }

    // Journal navigation
    private async void GoToJournal(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new JournalPage());
    }

    // Coping Tools navigation
    private async void GoToCopingTools(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new CopingToolsPage());
    }

    // Insights navigation
    private async void GoToInsights(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new InsightsPage());
    }

    // Crisis Plan navigation
    private async void GoToCrisisPlan(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new CrisisPlanPage());
    }
}