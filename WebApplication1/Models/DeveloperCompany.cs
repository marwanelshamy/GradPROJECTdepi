namespace PropAi.Models
{
    public class DeveloperCompany
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string LogoPath { get; set; }
        public int FoundedYear { get; set; }
        public string HQ { get; set; }
        public string Website { get; set; }

        public List<CompanyProject> Projects { get; set; }
        public List<CompanyReview> Reviews { get; set; }
        public List<CompanyAnalytics> Analytics { get; set; }
    }
}
