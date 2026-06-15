using PropAi.Data.Enum;
using System.ComponentModel.DataAnnotations;

namespace PropAi.ViewModels.Property
{
    public class PropertyEditViewModel
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        public decimal Price { get; set; }

        [Required]
        public string Location { get; set; }

        public double Lat { get; set; }
        public double Lng { get; set; }

        [Required]
        public int Area { get; set; }

        [Required]
        public PropertyType Type { get; set; }

        public int? CompanyProjectId { get; set; }
        public List<IFormFile>? NewImages { get; set; }
        public List<string>? ExistingImages { get; set; }
    }
}
