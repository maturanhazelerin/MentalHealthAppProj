using Plugin.LocalNotification;

namespace MentalHealthApp.Views;

public partial class NotificationsPage : ContentPage
{
    public NotificationsPage()
    {
        InitializeComponent();

        // Populate all three pickers with 30-minute intervals
        var timeList = new List<string>();
        for (int h = 0; h < 24; h++)
        {
            timeList.Add($"{h:D2}:00");
            timeList.Add($"{h:D2}:30");
        }

        MoodTimePicker.ItemsSource    = timeList;
        JournalTimePicker.ItemsSource = timeList;
        CopingTimePicker.ItemsSource  = timeList;

        // Sensible defaults
        MoodTimePicker.SelectedItem    = "07:00";
        JournalTimePicker.SelectedItem = "12:00";
        CopingTimePicker.SelectedItem  = "20:00";
    }

    private async void SaveNotificationsClicked(object sender, EventArgs e)
    {
#if !WINDOWS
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

        // Helper: parse a time string like "07:30" and build a DateTime for today
        // (bumped to tomorrow if the time has already passed today)
        static DateTime? GetScheduleTime(Picker picker)
        {
            var str = picker.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(str) || !TimeSpan.TryParse(str, out var ts))
                return null;
            var schedule = DateTime.Today.Add(ts);
            if (schedule < DateTime.Now) schedule = schedule.AddDays(1);
            return schedule;
        }

#if !WINDOWS
        LocalNotificationCenter.Current.Cancel(1001);
        LocalNotificationCenter.Current.Cancel(1002);
        LocalNotificationCenter.Current.Cancel(1003);
#endif

        string enabledReminders = string.Empty;

        if (MoodSwitch.IsToggled)
        {
            var t = GetScheduleTime(MoodTimePicker);
            if (t == null) { await DisplayAlert("Selection Required", "Please select a time for Mood Reminder.", "OK"); return; }
            enabledReminders += $"Mood Reminder at {MoodTimePicker.SelectedItem}\n";
#if !WINDOWS
            await LocalNotificationCenter.Current.Show(new NotificationRequest
            {
                NotificationId = 1001,
                Title          = "Mood Reminder",
                Description    = "Time to check and log your mood!",
                Schedule       = new NotificationRequestSchedule { NotifyTime = t, RepeatType = NotificationRepeat.Daily }
            });
#endif
        }

        if (JournalSwitch.IsToggled)
        {
            var t = GetScheduleTime(JournalTimePicker);
            if (t == null) { await DisplayAlert("Selection Required", "Please select a time for Journal Reminder.", "OK"); return; }
            enabledReminders += $"Journal Reminder at {JournalTimePicker.SelectedItem}\n";
#if !WINDOWS
            await LocalNotificationCenter.Current.Show(new NotificationRequest
            {
                NotificationId = 1002,
                Title          = "Journal Reminder",
                Description    = "Don't forget to write your journal entry today.",
                Schedule       = new NotificationRequestSchedule { NotifyTime = t, RepeatType = NotificationRepeat.Daily }
            });
#endif
        }

        if (CopingSwitch.IsToggled)
        {
            var t = GetScheduleTime(CopingTimePicker);
            if (t == null) { await DisplayAlert("Selection Required", "Please select a time for Coping Reminder.", "OK"); return; }
            enabledReminders += $"Coping Reminder at {CopingTimePicker.SelectedItem}\n";
#if !WINDOWS
            await LocalNotificationCenter.Current.Show(new NotificationRequest
            {
                NotificationId = 1003,
                Title          = "Coping Reminder",
                Description    = "Take a moment for a coping activity suggestion.",
                Schedule       = new NotificationRequestSchedule { NotifyTime = t, RepeatType = NotificationRepeat.Daily }
            });
#endif
        }

        if (string.IsNullOrEmpty(enabledReminders))
            enabledReminders = "No reminders enabled.";

#if WINDOWS
        await DisplayAlert(
            "Notification Settings Saved",
            $"Enabled:\n{enabledReminders}\n(Scheduling bypassed on Windows during debug; will run on Android/iOS.)",
            "OK");
#else
        await DisplayAlert(
            "Notification Settings Saved",
            $"Enabled:\n{enabledReminders}\nDaily notifications successfully scheduled!",
            "OK");
#endif
    }
}
