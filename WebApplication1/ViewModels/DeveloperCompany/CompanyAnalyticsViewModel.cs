namespace PropAi.ViewModels.DeveloperCompany
{
    public class CompanyAnalyticsViewModel
    {
        public int CompanyId { get; set; }
        public string CompanyName { get; set; }
        public int TotalViews { get; set; }
        public int TotalLeads { get; set; }
        public int TotalDeals { get; set; }
        public List<string> Months { get; set; }
        public List<int> ViewsPerMonth { get; set; }
        public List<int> LeadsPerMonth { get; set; }
        public List<int> DealsPerMonth { get; set; }
    }
}