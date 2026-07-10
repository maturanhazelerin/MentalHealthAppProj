using SQLite;

namespace MentalHealthApp.Models
{
    public class Strategy
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Text { get; set; }
    }
}