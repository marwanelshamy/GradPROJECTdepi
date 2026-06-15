using System.ComponentModel.DataAnnotations.Schema;

namespace PropAi.Models
{
    public class CompanyAnalytics
    {
        public int Id { get; set; }
      
        public int Views { get; set; }
        public int Leads { get; set; }
        public int DealsCount { get; set; }
        public DateTime Month { get; set; }

        [ForeignKey("DeveloperCompany")]
        public int CompanyId { get; set; }
        public DeveloperCompany DeveloperCompany { get; set; }
    }
}
