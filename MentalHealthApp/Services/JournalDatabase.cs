using MentalHealthApp.Models;
using Supabase;

namespace MentalHealthApp.Services;

/// <summary>
/// Service layer for Journal Database CRUD operations using Supabase PostgREST.
/// </summary>
public class JournalDatabase
{
    private readonly Supabase.Client _client;

    public JournalDatabase(Supabase.Client client)
    {
        _client = client;
    }

    /// <summary>Loads all journal entries for the current user, ordered by creation date descending.</summary>
    public async Task<List<JournalEntry>> GetJournalEntriesAsync()
    {
        var response = await _client
            .From<JournalEntry>()
            .Order("created_at", Postgrest.Constants.Ordering.Descending)
            .Get();

        return response.Models;
    }

    /// <summary>Searches journal entries by title or content matching the query, case-insensitive.</summary>
    public async Task<List<JournalEntry>> SearchJournalEntriesAsync(string query)
    {
        var allEntries = await GetJournalEntriesAsync();
        if (string.IsNullOrWhiteSpace(query))
            return allEntries;

        var cleanQuery = query.Trim();
        return allEntries
            .Where(e => e.Title.Contains(cleanQuery, StringComparison.OrdinalIgnoreCase) ||
                        e.Content.Contains(cleanQuery, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }


    /// <summary>Saves a journal entry (insert or update).</summary>
    public async Task SaveJournalEntryAsync(JournalEntry entry)
    {
        var userId = _client.Auth.CurrentUser?.Id;
        if (string.IsNullOrEmpty(userId))
            throw new InvalidOperationException("Cannot save entry: no authenticated user session.");

        entry.UserId    = userId;
        entry.UpdatedAt = DateTime.UtcNow;

        if (entry.Id == 0)
        {
            await _client
                .From<JournalEntry>()
                .Insert(entry, new Postgrest.QueryOptions { Returning = Postgrest.QueryOptions.ReturnType.Minimal });
        }
        else
        {
            await _client
                .From<JournalEntry>()
                .Update(entry, new Postgrest.QueryOptions { Returning = Postgrest.QueryOptions.ReturnType.Minimal });
        }
    }


    /// <summary>Deletes a journal entry from Supabase.</summary>
    public async Task DeleteJournalEntryAsync(JournalEntry entry)
    {
        await _client
            .From<JournalEntry>()
            .Delete(entry);
    }
}
