using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MentalHealthApp.Models;
using MentalHealthApp.Services;

namespace MentalHealthApp.ViewModels
{
    public class MoodStat
    {
        public string Emoji { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
        public int Count { get; set; }
        public double Percentage { get; set; }
        public string DisplayText => $"{Emoji} {Label}: {Count} ({Percentage:F0}%)";
        public Color BarColor { get; set; } = Colors.Gray;
        /// <summary>Value between 0.0 and 1.0 for binding to ProgressBar.Progress.</summary>
        public double ProgressValue => Percentage / 100.0;
    }

    public partial class InsightsViewModel : ObservableObject
    {
        private readonly MoodDatabase _database;

        [ObservableProperty]
        private int selectedDayRange = 7;

        [ObservableProperty]
        private List<MoodStat> moodStats = new();

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasNoData))]
        private bool hasData = false;

        public bool HasNoData => !HasData;

        // Track which filter button is active
        [ObservableProperty]
        private bool isThreeDaysActive = false;

        [ObservableProperty]
        private bool isSevenDaysActive = true;

        [ObservableProperty]
        private bool isThirtyDaysActive = false;

        private static readonly Dictionary<string, (string Label, Color Color)> MoodMap = new()
        {
            { "😊", ("Happy",   Color.FromArgb("#4A90E2")) },
            { "😢", ("Sad",     Color.FromArgb("#9B59B6")) },
            { "😠", ("Angry",   Color.FromArgb("#E74C3C")) },
            { "😐", ("Neutral", Color.FromArgb("#95A5A6")) },
            { "😰", ("Anxious", Color.FromArgb("#F39C12")) },
        };

        public InsightsViewModel(MoodDatabase database)
        {
            _database = database;
        }

        public async Task InitializeAsync()
        {
            await LoadInsightsAsync();
        }

        [RelayCommand]
        private async Task LoadInsightsAsync()
        {
            DateTime endDate = DateTime.Now;
            DateTime startDate = endDate.AddDays(-SelectedDayRange);

            List<MoodEntry> entries = await _database.GetMoodsForDateRangeAsync(startDate, endDate);

            if (entries.Count == 0)
            {
                MoodStats = new List<MoodStat>();
                HasData = false;
                return;
            }

            int total = entries.Count;

            MoodStats = entries
                .GroupBy(e => e.Mood)
                .Select(g =>
                {
                    string emoji = g.Key;
                    MoodMap.TryGetValue(emoji, out var info);
                    return new MoodStat
                    {
                        Emoji = emoji,
                        Label = info.Label ?? emoji,
                        Count = g.Count(),
                        Percentage = (double)g.Count() / total * 100,
                        BarColor = info.Color ?? Colors.Gray
                    };
                })
                .OrderByDescending(s => s.Count)
                .ToList();

            HasData = true;
        }

        [RelayCommand]
        private async Task SelectDayRange(string daysStr)
        {
            if (!int.TryParse(daysStr, out int days)) return;
            SelectedDayRange = days;
            IsThreeDaysActive = days == 3;
            IsSevenDaysActive = days == 7;
            IsThirtyDaysActive = days == 30;
            await LoadInsightsAsync();
        }
    }
}
