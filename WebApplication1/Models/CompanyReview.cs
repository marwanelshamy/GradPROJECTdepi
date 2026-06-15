using System.ComponentModel.DataAnnotations.Schema;

namespace PropAi.Models
{
    public class CompanyReview
    {
        public int Id { get; set; }
      
        public int Rating { get; set; }
        public string Comment { get; set; }
        public DateTime Date { get; set; }

        [ForeignKey("DeveloperCompany")]
        public int CompanyId { get; set; }
        public DeveloperCompany DeveloperCompany { get; set; }

        [ForeignKey("User")]
        public string UserId { get; set; }
        public User User { get; set; }
    }
}
