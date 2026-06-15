using PropAi.ViewModels.Property;

namespace PropAi.ViewModels.Home
{
    public class HomeViewModel
    {
        public List<PropertyCardViewModel> FeaturedProperties { get; set; }
        public List<PropertyCardViewModel> MostViewedProperties { get; set; }
        public List<PropAi.Models.Community> Communities { get; set; }
        // ↑ Use full namespace to avoid conflict
        public List<string> HotAreas { get; set; }
        public Dictionary<string, decimal> AvgPriceByLocation { get; set; }
    }
}