using MentalHealthApp.Views;

namespace MentalHealthApp.Views;

public partial class HomePage : ContentPage
{
    private string selectedMood = "";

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

    // Mood button clicked
    private void MoodClicked(object sender, EventArgs e)
    {
        Button button = (Button)sender;

        selectedMood = button.Text;

        SelectedMoodLabel.Text = $"Selected Mood: {selectedMood}";
        MoodNoteEditor.Text = "";

        MoodNoteFrame.IsVisible = true;
    }

    // Cancel button
    private void CancelMoodClicked(object sender, EventArgs e)
    {
        MoodNoteFrame.IsVisible = false;
        MoodNoteEditor.Text = "";
    }

    // Save button
    private async void SaveMoodClicked(object sender, EventArgs e)
    {
        string note = MoodNoteEditor.Text ?? "";

        // Backend will save the mood, date, and note here later.

        await DisplayAlert(
            "Mood Saved",
            $"Mood: {selectedMood}\n\nNote: {(string.IsNullOrWhiteSpace(note) ? "None" : note)}",
            "OK");

        MoodNoteFrame.IsVisible = false;
        MoodNoteEditor.Text = "";
    }
}