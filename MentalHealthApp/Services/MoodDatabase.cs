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
    /// Inserts or updates a mood entry for the given date.
    /// Uses an upsert so re-logging the same calendar day replaces the existing record.
    /// </summary>
    public async Task SaveMoodAsync(MoodEntry mood)
    {
        // Normalise to UTC midnight so the unique (user_id, date) constraint works
        // consistently regardless of local timezone.
        mood.Date = mood.Date.Date.ToUniversalTime();

        // ⚠️ UserId MUST be set explicitly before upserting.
        //    If we leave it as the default "" the JSON body contains "user_id":""
        //    which overrides the column's DEFAULT auth.uid() and fails the uuid cast.
        var userId = _client.Auth.CurrentUser?.Id;
        if (string.IsNullOrEmpty(userId))
            throw new InvalidOperationException("Cannot save mood: no authenticated user session.");

        mood.UserId = userId;

        // Conflict on the (user_id, date) unique constraint so that re-logging the
        // same calendar day updates the existing row rather than inserting a duplicate.
        await _client
            .From<MoodEntry>()
            .Upsert(mood, new Postgrest.QueryOptions
            {
                Returning = Postgrest.QueryOptions.ReturnType.Minimal
            });
    }


    /// <summary>Returns the mood entry for the given calendar date, or <c>null</c> if none.</summary>
    public async Task<MoodEntry?> GetMoodByDateAsync(DateTime date)
    {
        // Build an inclusive 24-hour UTC window for the requested date.
        var utcStart = date.Date.ToUniversalTime();
        var utcEnd   = utcStart.AddDays(1);

        var response = await _client
            .From<MoodEntry>()
            .Filter("date", Postgrest.Constants.Operator.GreaterThanOrEqual, utcStart.ToString("o"))
            .Filter("date", Postgrest.Constants.Operator.LessThan,           utcEnd.ToString("o"))
            .Limit(1)
            .Get();

        return response.Models.FirstOrDefault();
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
            .Get();

        return response.Models;
    }
}
