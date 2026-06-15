using System.ComponentModel.DataAnnotations;

namespace PropAi.ViewModels.AIRecommendation
{
    public class StepOneViewModel
    {
        [Required]
        public decimal MinBudget { get; set; }

        [Required]
        public decimal MaxBudget { get; set; }
    }
}