namespace PropAi.ViewModels.Community
{
    public class CommunityCardViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string ImagePath { get; set; }
        public string Location { get; set; }
        public string Lifestyle { get; set; }
        public int TotalProperties { get; set; }
        public decimal AveragePricePerM2 { get; set; }
    }
}