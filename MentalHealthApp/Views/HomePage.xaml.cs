using MentalHealthApp.ViewModels;

namespace MentalHealthApp.Views;

public partial class HomePage : ContentPage
{
    private readonly InsightsPage _insightsPage;

    public HomePage(HomeViewModel viewModel, InsightsPage insightsPage)
    {
        InitializeComponent();
        BindingContext = viewModel;
        _insightsPage = insightsPage;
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

    // Insights navigation — use injected InsightsPage (has its own ViewModel)
    private async void GoToInsights(object sender, EventArgs e)
    {
        await Navigation.PushAsync(_insightsPage);
    }

    // Crisis Plan navigation
    private async void GoToCrisisPlan(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new CrisisPlanPage());
    }
}