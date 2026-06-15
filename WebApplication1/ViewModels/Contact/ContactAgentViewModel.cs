using System.ComponentModel.DataAnnotations;

namespace PropAi.ViewModels.Contact
{
    public class ContactAgentViewModel
    {
        public string AgentId { get; set; }
        public string AgentName { get; set; }
        public string AgentEmail { get; set; }

        [Required]
        public string Message { get; set; }
    }
}
