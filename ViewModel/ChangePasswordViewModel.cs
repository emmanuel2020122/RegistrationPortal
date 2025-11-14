using System.ComponentModel.DataAnnotations;

namespace RegistrationPortal.ViewModel
{
    public class ChangePasswordViewModel
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [StringLength(30, MinimumLength = 8, ErrorMessage = "The {0} must be at least{2} and at most {1} characters long")]
        [DataType(DataType.Password)]
        [Compare("ConfirmNewPassword", ErrorMessage = "Password Does not match")]
        [Display(Name ="New Password")]
        public string NewPassword { get; set; }

        [Required(ErrorMessage = "Confirmng password is required")]
        [DataType(DataType.Password)]
        [Display(Name ="Confirm New Password")]
        public string ConfirmNewPassword { get; set; }

    }
}
