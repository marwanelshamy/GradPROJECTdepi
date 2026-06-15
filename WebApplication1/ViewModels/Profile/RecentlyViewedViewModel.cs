using PropAi.ViewModels.Property;

namespace PropAi.ViewModels.Profile
{
    public class RecentlyViewedViewModel
    {
        public int Id { get; set; }
        public DateTime ViewedAt { get; set; }
        public PropertyCardViewModel Property { get; set; }
    }
}