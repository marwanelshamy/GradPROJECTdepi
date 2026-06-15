using System.ComponentModel.DataAnnotations;

namespace PropAi.Models
{
    public class Community
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public string Description { get; set; }
        public string ImagePath { get; set; }
        public string Location { get; set; }
        public double Lat { get; set; }
        public double Lng { get; set; }
        public decimal AveragePricePerM2 { get; set; }
        public int TotalProperties { get; set; }
        public string Lifestyle { get; set; }
        // Example: "Family", "Luxury", "Investment", "Beach"

        // Navigation
        public List<Property> Properties { get; set; }
    }
}