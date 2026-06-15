using System.ComponentModel.DataAnnotations.Schema;

namespace PropAi.Models
{
    public class PricePrediction
    {
        public int Id { get; set; }
       
        public decimal PredictedPrice { get; set; }
        public DateTime GeneratedAt { get; set; }

        [ForeignKey("Property")]
        public int PropertyId { get; set; }
        public Property Property { get; set; }
    }
}
