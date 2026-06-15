using System.ComponentModel.DataAnnotations.Schema;

namespace PropAi.Models
{
    public class SavedSearch
    {
        public int Id { get; set; }
        public string Location { get; set; }
        public string PropertyType { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public DateTime SavedAt { get; set; }

        [ForeignKey("User")]
        public string UserId { get; set; }
        public User User { get; set; }
    }
}