using System.ComponentModel.DataAnnotations.Schema;

namespace PropAi.Models
{
    public class Wishlist
    {
        public int Id { get; set; }
        public DateTime SavedAt { get; set; }

        [ForeignKey("User")]
        public string UserId { get; set; }
        public User User { get; set; }

        [ForeignKey("Property")]
        public int PropertyId { get; set; }
        public Property Property { get; set; }
    }
}