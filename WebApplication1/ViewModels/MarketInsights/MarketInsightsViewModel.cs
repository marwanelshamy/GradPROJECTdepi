using PropAi.ViewModels.Property;

namespace PropAi.ViewModels.MarketInsights
{
    public class MarketInsightsViewModel
    {
        // Charts data
        public Dictionary<string, decimal> AvgPriceByLocation { get; set; }
        public Dictionary<string, int> CountByLocation { get; set; }
        public Dictionary<string, decimal> AvgPriceByType { get; set; }
        public Dictionary<string, int> PropertiesPerMonth { get; set; }

        // Hot areas
        public List<string> HotAreas { get; set; }

        // Most viewed
        public List<PropertyCardViewModel> MostViewedProperties { get; set; }

        // Summary stats
        public int TotalProperties { get; set; }
        public string MostExpensiveArea { get; set; }
        public string MostAffordableArea { get; set; }
        public decimal HighestAvgPrice { get; set; }
        public decimal LowestAvgPrice { get; set; }
    }
}