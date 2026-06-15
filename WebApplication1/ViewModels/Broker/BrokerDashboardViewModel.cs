using PropAi.Models;

namespace PropAi.ViewModels.Broker
{
    public class BrokerDashboardViewModel
    {
        public int TotalProperties { get; set; }
        public int TotalDeals { get; set; }
        public int PendingDeals { get; set; }
        public int TotalBuyers { get; set; }
        public int TotalSellers { get; set; }
        public List<Deal> RecentDeals { get; set; }
    }
}