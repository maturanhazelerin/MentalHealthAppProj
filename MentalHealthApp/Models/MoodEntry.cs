using SQLite;

namespace MentalHealthApp.Models
{
    public class MoodEntry
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public DateTime Date { get; set; }

        public string Mood { get; set; } = string.Empty;

        public string Note { get; set; } = string.Empty;
    }
}
