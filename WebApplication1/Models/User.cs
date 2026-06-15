using Microsoft.AspNetCore.Identity;
using PropAi.Data.Enum;

namespace PropAi.Models
{
    public class User : IdentityUser
    {

        public string FullName { get; set; }
        public UserRole Role {  get; set; }

        public List<Property> Properties { get; set; }
        public List<Deal> BuyerDeals { get; set; }
        public List<Deal> SellerDeals { get; set; }
        public List<Notification> Notifications { get; set; }
        public List<Message> SentMessages { get; set; }
        public List<Message> ReceivedMessages { get; set; }
        public List<CompanyReview> CompanyReviews { get; set; }

        public List<Wishlist> Wishlists { get; set; }
        public List<SavedSearch> SavedSearches { get; set; }
        public List<RecentlyViewed> RecentlyViewed { get; set; }
        public List<AIRecommendation> AIRecommendations { get; set; }
    }
}
