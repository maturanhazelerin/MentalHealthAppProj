using MentalHealthApp.ViewModels;

namespace MentalHealthApp.Views;

public partial class HomePage : ContentPage
{
    private readonly InsightsPage _insightsPage;
    private readonly JournalPage _journalPage;
    private readonly CrisisPlanPage _crisisPlanPage;

    public HomePage(HomeViewModel viewModel, InsightsPage insightsPage, JournalPage journalPage, CrisisPlanPage crisisPlanPage)
    {
        InitializeComponent();
        BindingContext = viewModel;
        _insightsPage  = insightsPage;
        _journalPage   = journalPage;
        _crisisPlanPage = crisisPlanPage;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is HomeViewModel viewModel)
        {
            viewModel.RefreshGreeting();
        }
    }


    // Journal navigation
    private async void GoToJournal(object sender, EventArgs e)
    {
        await Navigation.PushAsync(_journalPage);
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
        await Navigation.PushAsync(_crisisPlanPage);
    }
}