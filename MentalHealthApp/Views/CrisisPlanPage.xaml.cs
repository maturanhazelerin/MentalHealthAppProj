namespace MentalHealthApp.Views;

public partial class CrisisPlanPage : ContentPage
{
    public CrisisPlanPage()
    {
        InitializeComponent();
    }

    private void TriggersTabClicked(object sender, EventArgs e)
    {
        TriggersSection.IsVisible = true;
        StrategiesSection.IsVisible = false;
        ContactsSection.IsVisible = false;

        TriggersButton.TextColor = Color.FromArgb("#4A90E2");
        StrategiesButton.TextColor = Colors.Gray;
        ContactsButton.TextColor = Colors.Gray;

        TriggersLine.Color = Color.FromArgb("#4A90E2");
        StrategiesLine.Color = Colors.Transparent;
        ContactsLine.Color = Colors.Transparent;
    }

    private void StrategiesTabClicked(object sender, EventArgs e)
    {
        TriggersSection.IsVisible = false;
        StrategiesSection.IsVisible = true;
        ContactsSection.IsVisible = false;

        TriggersButton.TextColor = Colors.Gray;
        StrategiesButton.TextColor = Color.FromArgb("#4A90E2");
        ContactsButton.TextColor = Colors.Gray;

        TriggersLine.Color = Colors.Transparent;
        StrategiesLine.Color = Color.FromArgb("#4A90E2");
        ContactsLine.Color = Colors.Transparent;
    }

    private void ContactsTabClicked(object sender, EventArgs e)
    {
        TriggersSection.IsVisible = false;
        StrategiesSection.IsVisible = false;
        ContactsSection.IsVisible = true;

        TriggersButton.TextColor = Colors.Gray;
        StrategiesButton.TextColor = Colors.Gray;
        ContactsButton.TextColor = Color.FromArgb("#4A90E2");

        TriggersLine.Color = Colors.Transparent;
        StrategiesLine.Color = Colors.Transparent;
        ContactsLine.Color = Color.FromArgb("#4A90E2");
    }
}