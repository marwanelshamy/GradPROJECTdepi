using PropAi.Data.Enum;
using System.ComponentModel.DataAnnotations.Schema;

namespace PropAi.Models
{
    public class Property
    {
        public int Id { get; set; }
        public string Title { get; set; }

        public string Description { get; set; }
        public decimal Price { get; set; }
        public string Location { get; set; }
        public Double Lat { get; set; }
        public Double Lng { get; set; }
        public int Area { get; set; }
        public PropertyType Type { get; set; }
        public DateTime CreatedAt { get; set; }
        
        [ForeignKey("Seller")]
        public string SellerId { get; set; }
        public User Seller { get; set; }

        [ForeignKey("CompanyProject")]
        public int? CompanyProjectId { get; set; }
        public CompanyProject CompanyProject { get; set; }

        public List<PropertyImage> Images { get; set; }
        public List<VirtualTour> VirtualTours { get; set; }
        public List<Deal> Deals { get; set; }
        public PricePrediction PricePrediction { get; set; }

        [ForeignKey("Community")]
        public int? CommunityId { get; set; }
        public Community Community { get; set; }

        public List<Wishlist> Wishlists { get; set; }
        public List<RecentlyViewed> RecentlyViewed { get; set; }
        public List<AIRecommendation> AIRecommendations { get; set; }

        // New attributes
        public int Bedrooms { get; set; }
        public int Bathrooms { get; set; }
        public string Purpose { get; set; }
        // Buy, Rent, Invest
        public bool IsFeatured { get; set; }
        public bool IsAvailable { get; set; } = true;
        public int ViewsCount { get; set; }

    }
}
