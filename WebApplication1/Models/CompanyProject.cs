using PropAi.Data.Enum;
using System.ComponentModel.DataAnnotations.Schema;

namespace PropAi.Models
{
    public class CompanyProject
    {
        public int Id { get; set; }
       
        public string Name { get; set; }
        public string Location { get; set; }
        public int TotalUnits { get; set; }
        public CompanyProjectStatus Status { get; set; }

        [ForeignKey("DeveloperCompany")]
        public int CompanyId { get; set; }
        public DeveloperCompany DeveloperCompany { get; set; }

        public List<Property> Properties { get; set; }
    }
}
