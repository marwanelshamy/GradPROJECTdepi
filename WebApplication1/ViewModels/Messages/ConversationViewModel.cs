using System.ComponentModel.DataAnnotations;

namespace PropAi.ViewModels.Messages
{
    public class ConversationViewModel
    {
        public string OtherUserId { get; set; }
        public string OtherUserName { get; set; }
        public List<MessageViewModel> Messages { get; set; }

        [Required]
        public string NewMessage { get; set; }
    }
}