namespace PropAi.ViewModels.DeveloperCompany
{
    public class CompanyDirectoryViewModel
    {
        public List<CompanyProfileViewModel> Companies { get; set; }
        public string? SearchQuery { get; set; }
        public string? FilterByHQ { get; set; }
        public double FilterByRating { get; set; }
    }
}