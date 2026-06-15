using System.ComponentModel.DataAnnotations;

namespace PropAi.ViewModels.AIRecommendation
{
    public class StepTwoViewModel
    {
        [Required]
        public string Lifestyle { get; set; }
        // Family, Luxury, Beach, Investment
    }
}