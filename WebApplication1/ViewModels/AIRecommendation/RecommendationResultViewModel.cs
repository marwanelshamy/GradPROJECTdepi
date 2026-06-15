using PropAi.Data.Enum;

namespace PropAi.ViewModels.AIRecommendation
{
    public class RecommendationResultViewModel
    {
        public List<RecommendationItemViewModel> Recommendations { get; set; }
        public decimal MinBudget { get; set; }
        public decimal MaxBudget { get; set; }
        public string Lifestyle { get; set; }
        public string Purpose { get; set; }
        public List<string> PreferredAreas { get; set; }
    }

    public class RecommendationItemViewModel
    {
        public int PropertyId { get; set; }
        public string Title { get; set; }
        public decimal Price { get; set; }
        public string Location { get; set; }
        public int Area { get; set; }
        public PropertyType Type { get; set; }
        public string? ImagePath { get; set; }
        public string? CompanyName { get; set; }
        public int MatchPercentage { get; set; }
    }
}