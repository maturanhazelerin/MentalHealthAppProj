using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MentalHealthApp.Models;
using MentalHealthApp.Services;

namespace MentalHealthApp.ViewModels;

public partial class CalendarViewModel : ObservableObject
{
    private readonly MoodDatabase _database;

    // ── Selected day data ──────────────────────────────────────────────────

    [ObservableProperty]
    private DateTime selectedDate = DateTime.Today;

    [ObservableProperty]
    private string selectedDateText = "Tap a date below to view your mood";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasNoData))]
    private bool hasDateSelected = false;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasNoData))]
    private bool hasSavedData = false;

    /// <summary>All mood entries recorded for the selected date, ordered by time.</summary>
    public ObservableCollection<MoodEntry> DayMoods { get; } = new();

    /// <summary>True only after a date is tapped AND that date has no saved entries.</summary>
    public bool HasNoData => HasDateSelected && !HasSavedData;

    // ── Month navigation ───────────────────────────────────────────────────

    /// <summary>The first day of the currently displayed month.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CurrentMonthTitle))]
    private DateTime currentDisplayMonth =
        new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

    /// <summary>Display string for the month navigation header, e.g. "July 2026".</summary>
    public string CurrentMonthTitle => CurrentDisplayMonth.ToString("MMMM yyyy");

    public CalendarViewModel(MoodDatabase database)
    {
        _database = database;
    }

    // ── Commands ───────────────────────────────────────────────────────────

    [RelayCommand]
    private void PreviousMonth()
    {
        CurrentDisplayMonth = CurrentDisplayMonth.AddMonths(-1);
    }

    [RelayCommand]
    private void NextMonth()
    {
        CurrentDisplayMonth = CurrentDisplayMonth.AddMonths(1);
    }

    [RelayCommand]
    private async Task DayClickedAsync(DateTime date)
    {
        SelectedDate     = date;
        SelectedDateText = date.ToString("MMMM dd, yyyy");
        HasDateSelected  = true;

        DayMoods.Clear();

        var entries = await _database.GetMoodsByDateAsync(date);

        foreach (var entry in entries)
            DayMoods.Add(entry);

        HasSavedData = DayMoods.Count > 0;
    }
}
