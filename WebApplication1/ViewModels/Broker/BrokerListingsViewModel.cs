using PropAi.ViewModels.Property;

namespace PropAi.ViewModels.Broker
{
    public class BrokerListingsViewModel
    {
        public List<PropertyCardViewModel> Properties { get; set; }
        public int TotalCount { get; set; }
        public string? SearchQuery { get; set; }
    }
}