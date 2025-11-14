using Microsoft.AspNetCore.Identity;

namespace RegistrationPortal.Models
{
    public class Users : IdentityUser
    {
        public string FullName { get; set; }
    }
}
