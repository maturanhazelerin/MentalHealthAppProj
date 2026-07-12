using Supabase.Gotrue;
using Supabase.Gotrue.Interfaces;
using Newtonsoft.Json;
using Microsoft.Maui.Storage;

namespace MentalHealthApp.Services;

/// <summary>
/// Persists Supabase authentication sessions securely.
/// Uses synchronous Preferences to avoid async-over-sync deadlocks on the UI thread,
/// while backing up to SecureStorage in the background.
/// </summary>
public class SupabaseSessionHandler : IGotrueSessionPersistence<Session>
{
    private const string SessionKey = "supabase_session";

    public void SaveSession(Session session)
    {
        if (session == null) return;
        var json = JsonConvert.SerializeObject(session);
        
        // Save to Preferences synchronously (instant, deadlock-free)
        Preferences.Default.Set(SessionKey, json);

        // Backup to SecureStorage in the background (fire-and-forget)
        Task.Run(async () =>
        {
            try
            {
                await SecureStorage.Default.SetAsync(SessionKey, json);
            }
            catch {}
        });
    }

    public void DestroySession()
    {
        Preferences.Default.Remove(SessionKey);
        Task.Run(async () =>
        {
            try
            {
                SecureStorage.Default.Remove(SessionKey);
            }
            catch {}
        });
    }

    public Session? LoadSession()
    {
        // Load from Preferences first (deadlock-free)
        var json = Preferences.Default.Get(SessionKey, string.Empty);
        
        if (string.IsNullOrEmpty(json))
        {
            try
            {
                json = Task.Run(async () => await SecureStorage.Default.GetAsync(SessionKey)).Result;
            }
            catch
            {
                json = null;
            }
        }

        if (string.IsNullOrEmpty(json)) return null;

        try
        {
            return JsonConvert.DeserializeObject<Session>(json);
        }
        catch
        {
            return null;
        }
    }
}
