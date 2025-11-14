using System.ComponentModel.DataAnnotations;

namespace RegistrationPortal.ViewModel
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Name is required.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [StringLength(30, MinimumLength =8,ErrorMessage ="The {0} must be at least{2} and at most {1} characters long")]
        [DataType(DataType.Password)]
        [Compare("ConfirmPassword",ErrorMessage ="Password Does not match")]
        [Display(Name="Password")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Confirmng password is required")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        public string ConfirmPassword { get; set; }

        




    }
}
