using System.ComponentModel.DataAnnotations.Schema;

namespace PropAi.Models
{
    public class Message
    {
        public int Id { get; set; }
        
       
        public string Content { get; set; }
        public DateTime SentAt { get; set; }

        [ForeignKey("Sender")]
        public string SenderId { get; set; }
        public User Sender { get; set; }

        [ForeignKey("Receiver")]
        public string ReceiverId { get; set; }
        public User Receiver { get; set; }
    }
}
