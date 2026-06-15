using PropAi.ViewModels.Property;

namespace PropAi.ViewModels.Community
{
    public class CommunityDetailsViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string ImagePath { get; set; }
        public string Location { get; set; }
        public double Lat { get; set; }
        public double Lng { get; set; }
        public string Lifestyle { get; set; }
        public decimal AveragePricePerM2 { get; set; }
        public int TotalProperties { get; set; }
        public Dictionary<string, decimal> AvgPriceByType { get; set; }
        public List<PropertyCardViewModel> Properties { get; set; }
    }
}