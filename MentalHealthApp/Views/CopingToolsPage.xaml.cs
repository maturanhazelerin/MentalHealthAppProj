namespace MentalHealthApp.Views;
public partial class CopingToolsPage : ContentPage
{
    public CopingToolsPage()
    {
        InitializeComponent();
    }
    // Search
    private void OnSearchChanged(object sender, TextChangedEventArgs e)
    {
        var query = e.NewTextValue?.Trim().ToLower() ?? string.Empty;

        BreathingFrame.IsVisible = string.IsNullOrEmpty(query) || "breathing exercise".Contains(query);
        GroundingFrame.IsVisible = string.IsNullOrEmpty(query) || "grounding technique".Contains(query);
        StretchingFrame.IsVisible = string.IsNullOrEmpty(query) || "stretching".Contains(query);
        QuotesFrame.IsVisible = string.IsNullOrEmpty(query) || "motivational quotes".Contains(query);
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