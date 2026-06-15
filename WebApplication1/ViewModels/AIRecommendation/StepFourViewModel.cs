using System.ComponentModel.DataAnnotations;

namespace PropAi.ViewModels.AIRecommendation
{
    public class StepFourViewModel
    {
        [Required]
        public List<string> PreferredAreas { get; set; }
        // New Cairo, Sheikh Zayed, North Coast...
    }
}