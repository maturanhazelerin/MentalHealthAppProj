using Postgrest.Attributes;
using Postgrest.Models;

namespace MentalHealthApp.Models
{
    [Table("triggers")]
    public class Trigger : BaseModel
    {
        [PrimaryKey("id", false)]
        public long Id { get; set; }

        [Column("user_id")]
        public string UserId { get; set; } = string.Empty;

        [Column("text")]
        public string Text { get; set; } = string.Empty;
    }
}