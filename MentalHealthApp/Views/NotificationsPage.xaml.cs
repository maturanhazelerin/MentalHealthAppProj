using Plugin.LocalNotification;

namespace MentalHealthApp.Views;

public partial class NotificationsPage : ContentPage
{
    public NotificationsPage()
    {
        InitializeComponent();

        // Populate valid times at 30-minute intervals
        var timeList = new List<string>();
        for (int h = 0; h < 24; h++)
        {
            timeList.Add($"{h:D2}:00");
            timeList.Add($"{h:D2}:30");
        }
        ReminderTimePicker.ItemsSource = timeList;
        ReminderTimePicker.SelectedItem = "20:00"; // Default
    }


    private async void SaveNotificationsClicked(object sender, EventArgs e)
    {
#if !WINDOWS
        // Request permissions if not granted (Android/iOS)
        if (!await LocalNotificationCenter.Current.AreNotificationsEnabled())
        {
            var granted = await LocalNotificationCenter.Current.RequestNotificationPermission();
            if (!granted)
            {
                await DisplayAlert("Permission Denied", "Notification permission was not granted. Cannot schedule reminders.", "OK");
                return;
            }
        }
#endif

        // Get selected time from Picker
        var selectedTimeStr = ReminderTimePicker.SelectedItem?.ToString();
        if (string.IsNullOrEmpty(selectedTimeStr) || !TimeSpan.TryParse(selectedTimeStr, out var time))
        {
            await DisplayAlert("Selection Required", "Please select a reminder time from the dropdown list.", "OK");
            return;
        }

        // Calculate schedule starting time
        var todaySchedule = DateTime.Today.Add(time);
        if (todaySchedule < DateTime.Now)
        {
            todaySchedule = todaySchedule.AddDays(1);
        }

#if !WINDOWS
        // Cancel previous notifications
        LocalNotificationCenter.Current.Cancel(1001);
        LocalNotificationCenter.Current.Cancel(1002);
        LocalNotificationCenter.Current.Cancel(1003);
#endif

        string enabledReminders = "";

        if (MoodSwitch.IsToggled)
        {
            enabledReminders += "Mood Reminder\n";
#if !WINDOWS
            var request = new NotificationRequest
            {
                NotificationId = 1001,
                Title = "😊 Mood Reminder",
                Description = "Time to check and log your mood!",
                Schedule = new NotificationRequestSchedule
                {
                    NotifyTime = todaySchedule,
                    RepeatType = NotificationRepeat.Daily
                }
            };
            await LocalNotificationCenter.Current.Show(request);
#endif
        }

        if (JournalSwitch.IsToggled)
        {
            enabledReminders += "Journal Reminder\n";
#if !WINDOWS
            var request = new NotificationRequest
            {
                NotificationId = 1002,
                Title = "📝 Journal Reminder",
                Description = "Don't forget to write your journal entry today.",
                Schedule = new NotificationRequestSchedule
                {
                    NotifyTime = todaySchedule,
                    RepeatType = NotificationRepeat.Daily
                }
            };
            await LocalNotificationCenter.Current.Show(request);
#endif
        }

        if (CopingSwitch.IsToggled)
        {
            enabledReminders += "Coping Reminder\n";
#if !WINDOWS
            var request = new NotificationRequest
            {
                NotificationId = 1003,
                Title = "🧘 Coping Reminder",
                Description = "Take a moment for a coping activity suggestion.",
                Schedule = new NotificationRequestSchedule
                {
                    NotifyTime = todaySchedule,
                    RepeatType = NotificationRepeat.Daily
                }
            };
            await LocalNotificationCenter.Current.Show(request);
#endif
        }

        if (enabledReminders == "")
        {
            enabledReminders = "No reminders enabled.";
        }

#if WINDOWS
        await DisplayAlert(
            "Notification Settings Saved",
            $"Enabled:\n{enabledReminders}\nReminder Time: {selectedTimeStr}\n\n(Note: Notification scheduling is saved. Scheduling is bypassed on Windows during debug, but will run on Android/iOS.)",
            "OK");
#else
        await DisplayAlert(
            "Notification Settings Saved",
            $"Enabled:\n{enabledReminders}\nReminder Time: {selectedTimeStr}\n\nDaily notifications successfully scheduled starting at {todaySchedule:g}!",
            "OK");
#endif
    }
}