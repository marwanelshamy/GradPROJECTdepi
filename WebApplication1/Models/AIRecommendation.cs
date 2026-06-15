using System.ComponentModel.DataAnnotations.Schema;

namespace PropAi.Models
{
    public class AIRecommendation
    {
        public int Id { get; set; }
        public decimal MinBudget { get; set; }
        public decimal MaxBudget { get; set; }
        public string Lifestyle { get; set; }
        // Family, Luxury, Investment, Beach
        public string Purpose { get; set; }
        // Buy, Invest
        public string PreferredAreas { get; set; }
        // Comma separated: "New Cairo, Sheikh Zayed"
        public int MatchPercentage { get; set; }
        public DateTime CreatedAt { get; set; }

        [ForeignKey("User")]
        public string UserId { get; set; }
        public User User { get; set; }

        [ForeignKey("Property")]
        public int PropertyId { get; set; }
        public Property Property { get; set; }
    }
}