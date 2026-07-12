using Postgrest.Attributes;
using Postgrest.Models;

namespace MentalHealthApp.Models
{
    [Table("contacts")]
    public class Contact : BaseModel
    {
        [PrimaryKey("id", false)]
        public long Id { get; set; }

        [Column("user_id")]
        public string UserId { get; set; } = string.Empty;

        [Column("name")]
        public string Name { get; set; } = string.Empty;

        [Column("phone")]
        public string Phone { get; set; } = string.Empty;
    }
}