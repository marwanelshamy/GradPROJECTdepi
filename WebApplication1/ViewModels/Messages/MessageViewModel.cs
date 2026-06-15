namespace PropAi.ViewModels.Messages
{
    public class MessageViewModel
    {
        public int Id { get; set; }
        public string Content { get; set; }
        public DateTime SentAt { get; set; }
        public string SenderName { get; set; }
        public string ReceiverId { get; set; }
        public bool IsMyMessage { get; set; }
    }
}