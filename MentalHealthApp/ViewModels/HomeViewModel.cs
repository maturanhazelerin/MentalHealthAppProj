using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MentalHealthApp.Models;
using MentalHealthApp.Services;

namespace MentalHealthApp.ViewModels;

public partial class HomeViewModel : ObservableObject
{
    private readonly MoodDatabase  _database;
    private readonly IAuthService  _authService;

    // ── Greeting ────────────────────────────────────────────────────────────

    [ObservableProperty]
    private string greetingText = "Hi! 👋";

    // ── Mood input state ────────────────────────────────────────────────────

    [ObservableProperty]
    private string selectedMood = string.Empty;

    [ObservableProperty]
    private string noteText = string.Empty;

    [ObservableProperty]
    private bool isMoodNoteVisible = false;

    public HomeViewModel(MoodDatabase database, IAuthService authService)
    {
        _database    = database;
        _authService = authService;

        RefreshGreeting();
    }

    public void RefreshGreeting()
    {
        var name = _authService.CurrentSession?.FullName;
        GreetingText = string.IsNullOrWhiteSpace(name)
            ? "Hi! 👋"
            : $"Hi, {name.Split(' ')[0]}! 👋";
    }


    // ── Commands ─────────────────────────────────────────────────────────────

    [RelayCommand]
    private void SelectMood(string mood)
    {
        SelectedMood      = mood;
        NoteText          = string.Empty;
        IsMoodNoteVisible = true;
    }

    [RelayCommand]
    private void CancelMood()
    {
        IsMoodNoteVisible = false;
        NoteText          = string.Empty;
    }

    [RelayCommand]
    private async Task SaveMoodAsync()
    {
        var entry = new MoodEntry
        {
            Date = DateTime.Now,
            Mood = SelectedMood,
            Note = NoteText ?? string.Empty
        };

        try
        {
            await _database.SaveMoodAsync(entry);

            // Reset UI state only on success
            IsMoodNoteVisible = false;
            NoteText          = string.Empty;
            SelectedMood      = string.Empty;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[SaveMood] Error: {ex}");
            await Shell.Current.DisplayAlert(
                "Save Failed",
                $"Could not save mood: {ex.Message}",
                "OK");
        }
    }

}
