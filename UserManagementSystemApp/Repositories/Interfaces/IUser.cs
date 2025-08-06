namespace UserManagementSystemApp.Repositories.Interfaces
{
    public interface IUser
    {
        string Id { get; set; }
        string UserName { get; set; }
        string Email { get; set; }
        bool EmailConfirmed { get; set; }
        string? FirstName { get; set; } 
        string? LastName { get; set; }  
        DateTime? DateOfBirth { get; set; } 
        string? Address { get; set; }
        string? City { get; set; }
        string? State { get; set; }
        string? PostalCode { get; set; }
        string? Country { get; set; }
        string? PhoneNumber { get; set; } 
        string? ProfilePictureUrl { get; set; }
        string? Bio { get; set; }
        DateTime CreatedAt { get; set; } 
        DateTime UpdatedAt { get; set; }
        bool IsActive { get; set; }
    }
}
