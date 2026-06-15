using System.ComponentModel.DataAnnotations.Schema;

namespace PropAi.Models
{
    public class VirtualTour
    {
        public int Id { get; set; }
        
        public string FilePath { get; set; }
        public string ThumbnailPath { get; set; }

        [ForeignKey("Property")]
        public int PropertyId { get; set; }
        public Property Property { get; set; }
    }
}
