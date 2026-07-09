namespace MentalHealthApp.Views;

public partial class CopingToolsPage : ContentPage
{
    public CopingToolsPage()
    {
        InitializeComponent();
    }

    // Search (frontend only for now)
    private void OnSearchChanged(object sender, TextChangedEventArgs e)
    {
        // Filtering will be implemented later
    }

    // Breathing Exercise
    private async void BreathingClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new BreathingExercisePage());
    }

    // Grounding Technique
    private async void GroundingClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new GroundingTechniquePage());
    }

    // Stretching
    private async void StretchingClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new StretchingPage());
    }

    // Motivational Quotes
    private async void QuotesClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new MotivationalQuotesPage());
    }
}