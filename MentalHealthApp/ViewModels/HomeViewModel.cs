using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MentalHealthApp.Models;
using MentalHealthApp.Services;

namespace MentalHealthApp.ViewModels
{
    public partial class HomeViewModel : ObservableObject
    {
        private readonly MoodDatabase _database;

        [ObservableProperty]
        private string selectedMood = string.Empty;

        [ObservableProperty]
        private string noteText = string.Empty;

        [ObservableProperty]
        private bool isMoodNoteVisible = false;

        public HomeViewModel(MoodDatabase database)
        {
            _database = database;
        }

        [RelayCommand]
        private void SelectMood(string mood)
        {
            SelectedMood = mood;
            NoteText = string.Empty;
            IsMoodNoteVisible = true;
        }

        [RelayCommand]
        private void CancelMood()
        {
            IsMoodNoteVisible = false;
            NoteText = string.Empty;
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

            await _database.SaveMoodAsync(entry);

            // Reset UI state
            IsMoodNoteVisible = false;
            NoteText = string.Empty;
            SelectedMood = string.Empty;
        }
    }
}
