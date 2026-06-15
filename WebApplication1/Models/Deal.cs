using PropAi.Data.Enum;
using System.ComponentModel.DataAnnotations.Schema;

namespace PropAi.Models
{
    public class Deal
    {
        public int Id { get; set; }
        
        public DealStatus Status { get; set; }
        public DateTime Date { get; set; }

        [ForeignKey("Property")]
        public int PropertyId { get; set; }
        public Property Property { get; set; }

        [ForeignKey("Buyer")]
        public string BuyerId { get; set; }
        public User Buyer { get; set; }

        [ForeignKey("Seller")]
        public string SellerId { get; set; }
        public User Seller { get; set; }

    }
}
