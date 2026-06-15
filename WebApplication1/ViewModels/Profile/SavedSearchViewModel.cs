namespace PropAi.ViewModels.Profile
{
    public class SavedSearchViewModel
    {
        public int Id { get; set; }
        public string? Location { get; set; }
        public string? PropertyType { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public DateTime SavedAt { get; set; }
    }
}
