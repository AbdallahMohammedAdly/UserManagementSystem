using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Collections.Generic;
using UserManagementSystemApp.Models;
using UserManagementSystemApp.ViewModel.DTOs;

namespace UserManagementSystemApp.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<IEnumerable<UserViewModel>> GetAllUsersAsync(string? searchTerm = null); 
        Task<UserViewModel?> GetUserByIdAsync(string id); 
        Task<UserViewModel?> GetUserByEmailAsync(string email); 
        Task<bool> AddUserAsync(UserCreateModel model, string password); 
        Task<bool> UpdateUserAsync(UserUpdateModel model); 
        Task<bool> DeleteUserAsync(string id);
        Task<IEnumerable<UserViewModel>> SearchUsersAsync(string searchTerm); 
    }
}
