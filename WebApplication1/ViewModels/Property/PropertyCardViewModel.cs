using PropAi.Data.Enum;

namespace PropAi.ViewModels.Property
{
    public class PropertyCardViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public decimal Price { get; set; }
        public string Location { get; set; }
        public int Area { get; set; }
        public PropertyType Type { get; set; }
        public string? ImagePath { get; set; }
        public string? CompanyName { get; set; }
    }
}