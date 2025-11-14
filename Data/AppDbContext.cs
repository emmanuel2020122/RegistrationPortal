using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RegistrationPortal.Models;

namespace RegistrationPortal.Data
{
    public class AppDbContext : IdentityDbContext<Users>
    {
        public DbSet<Account> Accounts { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }
        

    }
}
