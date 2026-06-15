namespace PropAi.ViewModels.DeveloperCompany
{
    public class CompanyProfileViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string LogoPath { get; set; }
        public int FoundedYear { get; set; }
        public string HQ { get; set; }
        public string Website { get; set; }
        public int TotalProjects { get; set; }
        public double AverageRating { get; set; }
        public List<CompanyProjectViewModel> Projects { get; set; }
        public List<CompanyReviewViewModel> Reviews { get; set; }
    }
}