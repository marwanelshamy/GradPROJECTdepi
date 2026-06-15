namespace PropAi.ViewModels.DeveloperCompany
{
    public class CompanyReviewViewModel
    {
        public int Id { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; }
        public DateTime Date { get; set; }
        public string ReviewerName { get; set; }
        public int CompanyId { get; set; }
    }
}