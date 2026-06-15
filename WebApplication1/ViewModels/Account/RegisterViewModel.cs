using PropAi.Data.Enum;
using System.ComponentModel.DataAnnotations;

namespace PropAi.ViewModels.Account
{
    public class RegisterViewModel
    {
        [Required]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [MinLength(6)]
        public string Password { get; set; }

        [Required]
        [Compare("Password")]
        public string ConfirmPassword { get; set; }

        [Required]
        public UserRole Role { get; set; }
    }
}
