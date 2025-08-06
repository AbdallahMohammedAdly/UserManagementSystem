using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using UserManagementSystemApp.Models;

namespace UserManagementSystemApp.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser,IdentityRole ,string>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<ApplicationUser>().Property(u => u.FirstName).HasMaxLength(100);
            builder.Entity<ApplicationUser>().Property(u => u.LastName).HasMaxLength(100);

        }
    }
}
