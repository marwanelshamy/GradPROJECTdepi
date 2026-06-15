using PropAi.ViewModels.Property;

namespace PropAi.ViewModels.Wishlist
{
    public class WishlistViewModel
    {
        public List<PropertyCardViewModel> Properties { get; set; }
        public int TotalCount { get; set; }
    }
}