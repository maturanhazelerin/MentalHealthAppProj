using Postgrest.Attributes;
using Postgrest.Models;

namespace MentalHealthApp.Models;

/// <summary>
/// Maps to the <c>journal_entries</c> table in Supabase.
/// Inherits from <see cref="BaseModel"/> for PostgREST serialisation.
/// </summary>
[Table("journal_entries")]
public class JournalEntry : BaseModel
{
    [PrimaryKey("id", false)]
    public long Id { get; set; }

    [Column("user_id")]
    public string UserId { get; set; } = string.Empty;

    [Column("title")]
    public string Title { get; set; } = string.Empty;

    [Column("content")]
    public string Content { get; set; } = string.Empty;

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
