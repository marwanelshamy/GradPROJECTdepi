using System.ComponentModel.DataAnnotations;

namespace PropAi.ViewModels.AIRecommendation
{
    public class StepThreeViewModel
    {
        [Required]
        public string Purpose { get; set; }
        // Buy, Invest
    }
}