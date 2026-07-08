namespace MentalHealthApp.Views;

public partial class NotificationsPage : ContentPage
{
    public NotificationsPage()
    {
        InitializeComponent();

        // Default reminder time
        ReminderTime.Time = new TimeSpan(20, 0, 0); // 8:00 PM
    }


    private async void SaveNotificationsClicked(object sender, EventArgs e)
    {
        string enabledReminders = "";

        if (MoodSwitch.IsToggled)
        {
            enabledReminders += "Mood Reminder\n";
        }

        if (JournalSwitch.IsToggled)
        {
            enabledReminders += "Journal Reminder\n";
        }

        if (CopingSwitch.IsToggled)
        {
            enabledReminders += "Coping Reminder\n";
        }


        if (enabledReminders == "")
        {
            enabledReminders = "No reminders enabled.";
        }


        await DisplayAlert(
            "Notification Settings Saved",
            $"Enabled:\n{enabledReminders}\nReminder Time: {ReminderTime.Time}",
            "OK");
    }
}