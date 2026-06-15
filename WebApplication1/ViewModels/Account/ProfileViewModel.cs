using PropAi.Data.Enum;

namespace PropAi.ViewModels.Account
{
    public class ProfileViewModel
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public UserRole Role { get; set; }
        public string? CompanyLogoPath { get; set; }
    }
}
