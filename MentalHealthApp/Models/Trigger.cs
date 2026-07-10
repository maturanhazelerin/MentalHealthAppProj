using SQLite;

namespace MentalHealthApp.Models
{
    public class Trigger
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Text { get; set; }
    }
}