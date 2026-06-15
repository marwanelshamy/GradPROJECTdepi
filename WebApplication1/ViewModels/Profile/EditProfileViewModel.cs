using System.ComponentModel.DataAnnotations;

namespace PropAi.ViewModels.Profile
{
    public class EditProfileViewModel
    {
        [Required]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}