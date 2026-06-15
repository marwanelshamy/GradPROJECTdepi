using PropAi.Data.Enum;

namespace PropAi.ViewModels.Property
{
    public class PropertyDetailsViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public decimal PredictedPrice { get; set; }
        public string Location { get; set; }
        public double Lat { get; set; }
        public double Lng { get; set; }
        public int Area { get; set; }
        public PropertyType Type { get; set; }
        public string SellerName { get; set; }
        public string SellerId { get; set; }
        public string? CompanyName { get; set; }
        public string? CompanyLogoPath { get; set; }
        public List<string> ImagePaths { get; set; }
        public string? VirtualTourPath { get; set; }
    }
}