using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MentalHealthApp.Models;
using MentalHealthApp.Services;

namespace MentalHealthApp.ViewModels;

public partial class JournalViewModel : BaseViewModel
{
    private readonly JournalDatabase _database;

    // ── Properties ─────────────────────────────────────────────────────────────

    [ObservableProperty]
    private ObservableCollection<JournalEntry> journalEntries = new();

    [ObservableProperty]
    private string searchQuery = string.Empty;

    [ObservableProperty]
    private bool isBusy;

    // Overlay Editor state
    [ObservableProperty]
    private bool isEditorVisible = false;

    [ObservableProperty]
    private string editorTitleText = "New Journal Entry";

    [ObservableProperty]
    private string entryTitle = string.Empty;

    [ObservableProperty]
    private string entryContent = string.Empty;

    [ObservableProperty]
    private bool isDeleteButtonVisible = false;

    private JournalEntry? _selectedEntry;

    public JournalViewModel(JournalDatabase database)
    {
        _database = database;
    }

    partial void OnSearchQueryChanged(string? value)
    {
        if (string.IsNullOrEmpty(value))
        {
            _ = LoadEntriesAsync();
        }
    }

    // ── Commands ───────────────────────────────────────────────────────────────

    [RelayCommand]
    private async Task LoadEntriesAsync()
    {
        IsBusy = true;
        try
        {
            var entries = await _database.GetJournalEntriesAsync();
            JournalEntries = new ObservableCollection<JournalEntry>(entries);
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Failed to load entries: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task SearchAsync()
    {
        IsBusy = true;
        try
        {
            var entries = await _database.SearchJournalEntriesAsync(SearchQuery);
            JournalEntries = new ObservableCollection<JournalEntry>(entries);
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Search failed: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private void AddEntry()
    {
        _selectedEntry        = null;
        EntryTitle            = string.Empty;
        EntryContent          = string.Empty;
        EditorTitleText       = "New Journal Entry";
        IsDeleteButtonVisible = false;
        IsEditorVisible       = true;
    }

    [RelayCommand]
    private void EditEntry(JournalEntry entry)
    {
        _selectedEntry        = entry;
        EntryTitle            = entry.Title;
        EntryContent          = entry.Content;
        EditorTitleText       = "Edit Journal Entry";
        IsDeleteButtonVisible = true;
        IsEditorVisible       = true;
    }

    [RelayCommand]
    private async Task SaveEntryAsync()
    {
        if (string.IsNullOrWhiteSpace(EntryTitle))
        {
            ErrorMessage = "Title cannot be empty.";
            return;
        }

        IsBusy = true;
        try
        {
            var entry = _selectedEntry ?? new JournalEntry { CreatedAt = DateTime.UtcNow };
            entry.Title   = EntryTitle;
            entry.Content = EntryContent;

            await _database.SaveJournalEntryAsync(entry);
            IsEditorVisible = false;

            await LoadEntriesAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Failed to save: {ex.Message}";
            await Shell.Current.DisplayAlert("Save Failed", $"Could not save entry: {ex.Message}", "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task DeleteEntryAsync()
    {
        if (_selectedEntry == null) return;

        IsBusy = true;
        try
        {
            await _database.DeleteJournalEntryAsync(_selectedEntry);
            IsEditorVisible = false;

            await LoadEntriesAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Failed to delete: {ex.Message}";
            await Shell.Current.DisplayAlert("Delete Failed", $"Could not delete entry: {ex.Message}", "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }


    [RelayCommand]
    private void CancelEdit()
    {
        IsEditorVisible       = false;
        _selectedEntry        = null;
        EntryTitle            = string.Empty;
        EntryContent          = string.Empty;
        ErrorMessage          = string.Empty;
        IsDeleteButtonVisible = false;
    }
}
