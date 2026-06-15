using System.ComponentModel.DataAnnotations.Schema;

namespace PropAi.Models
{
    public class RecentlyViewed
    {
        public int Id { get; set; }
        public DateTime ViewedAt { get; set; }

        [ForeignKey("User")]
        public string UserId { get; set; }
        public User User { get; set; }

        [ForeignKey("Property")]
        public int PropertyId { get; set; }
        public Property Property { get; set; }
    }
}