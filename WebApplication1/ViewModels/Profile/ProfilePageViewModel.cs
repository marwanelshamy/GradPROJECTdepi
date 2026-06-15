using PropAi.Data.Enum;
using PropAi.ViewModels.Property;

namespace PropAi.ViewModels.Profile
{
    public class ProfilePageViewModel
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public UserRole Role { get; set; }
        public int UnreadCount { get; set; }
        public int TotalProperties { get; set; }
        public int TotalWishlisted { get; set; }

        public List<PropertyCardViewModel> Properties { get; set; }
        public List<PropertyCardViewModel> WishlistedProperties { get; set; }

        // ── New ──
        public List<PropertyCardViewModel> RecentlyViewed { get; set; }
        public List<SavedSearchViewModel> SavedSearches { get; set; }
    }
}