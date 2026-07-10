using SQLite;

namespace MentalHealthApp.Models
{
    public class Contact
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Name { get; set; }

        public string Phone { get; set; }
    }
}