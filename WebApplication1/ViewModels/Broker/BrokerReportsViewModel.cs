namespace PropAi.ViewModels.Broker
{
    public class BrokerReportsViewModel
    {
        public int TotalDeals { get; set; }
        public int ApprovedDeals { get; set; }
        public int RejectedDeals { get; set; }
        public int CancelledDeals { get; set; }
        public decimal TotalRevenue { get; set; }
        public List<string> Months { get; set; }
        public List<int> DealsPerMonth { get; set; }
    }
}