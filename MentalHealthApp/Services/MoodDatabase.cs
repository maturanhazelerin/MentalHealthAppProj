using MentalHealthApp.Models;
using Supabase;

namespace MentalHealthApp.Services;

/// <summary>
/// Replaces the SQLite-based mood store with a Supabase PostgREST implementation.
/// All queries are automatically filtered by the authenticated user's ID via RLS policies
/// configured on the <c>mood_entries</c> table.
/// </summary>
public class MoodDatabase
{
    private readonly Supabase.Client _client;

    public MoodDatabase(Supabase.Client client)
    {
        _client = client;
    }

    /// <summary>
    /// Inserts a new mood entry, preserving the full timestamp so multiple moods
    /// can be recorded per day at different times.
    /// </summary>
    public async Task SaveMoodAsync(MoodEntry mood)
    {
        // Keep the full local time (converted to UTC) so per-day, per-time queries work.
        mood.Date = mood.Date.ToUniversalTime();

        var userId = _client.Auth.CurrentUser?.Id;
        if (string.IsNullOrEmpty(userId))
            throw new InvalidOperationException("Cannot save mood: no authenticated user session.");

        mood.UserId = userId;

        // Insert (not Upsert) — multiple entries per day are now allowed.
        await _client
            .From<MoodEntry>()
            .Insert(mood, new Postgrest.QueryOptions
            {
                Returning = Postgrest.QueryOptions.ReturnType.Minimal
            });
    }

    /// <summary>Returns all mood entries for the given calendar date, ordered by time ascending.</summary>
    public async Task<List<MoodEntry>> GetMoodsByDateAsync(DateTime date)
    {
        // Build an inclusive 24-hour UTC window for the requested local date.
        var utcStart = date.Date.ToUniversalTime();
        var utcEnd   = utcStart.AddDays(1);

        var response = await _client
            .From<MoodEntry>()
            .Filter("date", Postgrest.Constants.Operator.GreaterThanOrEqual, utcStart.ToString("o"))
            .Filter("date", Postgrest.Constants.Operator.LessThan,           utcEnd.ToString("o"))
            .Order("date", Postgrest.Constants.Ordering.Ascending)
            .Get();

        return response.Models;
    }

    /// <summary>Returns all mood entries whose date falls within [startDate, endDate] inclusive.</summary>
    public async Task<List<MoodEntry>> GetMoodsForDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        var utcStart = startDate.Date.ToUniversalTime();
        var utcEnd   = endDate.Date.AddDays(1).ToUniversalTime(); // exclusive upper bound

        var response = await _client
            .From<MoodEntry>()
            .Filter("date", Postgrest.Constants.Operator.GreaterThanOrEqual, utcStart.ToString("o"))
            .Filter("date", Postgrest.Constants.Operator.LessThan,           utcEnd.ToString("o"))
            .Order("date", Postgrest.Constants.Ordering.Ascending)
            .Get();

        return response.Models;
    }
}
