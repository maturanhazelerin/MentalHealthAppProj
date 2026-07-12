using Postgrest.Attributes;
using Postgrest.Models;

namespace MentalHealthApp.Models;

/// <summary>
/// Maps to the <c>mood_entries</c> table in Supabase.
/// Inherits from <see cref="BaseModel"/> so the Postgrest client can
/// serialize/deserialize it automatically.
/// </summary>
[Table("mood_entries")]
public class MoodEntry : BaseModel
{
    [PrimaryKey("id", false)]
    public long Id { get; set; }

    [Column("user_id")]
    public string UserId { get; set; } = string.Empty;

    /// <summary>Stored as a timezone-aware timestamp in Postgres.</summary>
    [Column("date")]
    public DateTime Date { get; set; }

    [Column("mood")]
    public string Mood { get; set; } = string.Empty;

    [Column("note")]
    public string Note { get; set; } = string.Empty;
}
