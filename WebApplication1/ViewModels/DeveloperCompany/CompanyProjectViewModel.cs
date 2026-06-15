using PropAi.Data.Enum;

namespace PropAi.ViewModels.DeveloperCompany
{
    public class CompanyProjectViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
        public int TotalUnits { get; set; }
        public CompanyProjectStatus Status { get; set; }
        public int CompanyId { get; set; }
        public string CompanyName { get; set; }
    }
}