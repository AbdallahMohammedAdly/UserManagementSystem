using Microsoft.AspNetCore.Identity;

namespace UserManagementSystemApp.Models
{
    public class ApplicationUser:IdentityUser 
    {
        // Additional properties can be added here
        // For example, you can add FirstName, LastName, etc.
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public DateTime? DateOfBirth { get; set; }

        public string? Address { get; set; }

        public string? City { get; set; }

        public string? State { get; set; }

        public string? PostalCode { get; set; }

        public string? Country { get; set; }

        public string? ProfilePictureUrl { get; set; }

        public string? Bio { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public bool IsActive { get; set; } = true;

     
    }
}
