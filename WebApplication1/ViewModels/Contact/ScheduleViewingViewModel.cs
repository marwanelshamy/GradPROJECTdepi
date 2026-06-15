using System.ComponentModel.DataAnnotations;

namespace PropAi.ViewModels.Contact
{
    public class ScheduleViewingViewModel
    {
        public int PropertyId { get; set; }
        public string AgentId { get; set; }
        public string AgentName { get; set; }

        [Required]
        public DateTime PreferredDate { get; set; }

        [Required]
        public string PreferredTime { get; set; }

        public string? Notes { get; set; }
    }
}
