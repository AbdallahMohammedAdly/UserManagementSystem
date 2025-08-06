using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using UserManagementSystemApp.Models;
using UserManagementSystemApp.Repositories.Interfaces;
using UserManagementSystemApp.ViewModel.DTOs;

namespace UserManagementSystemApp.Repositories.repositories
{
    public class UserRepository : IUserRepository

    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<UserRepository> _logger; // حقن Logger

        public UserRepository(UserManager<ApplicationUser> userManager, ILogger<UserRepository> logger)
        {
            _userManager = userManager;
            _logger = logger;
        }

        // تحويل ApplicationUser إلى UserViewModel (يتضمن الأدوار)
        private async Task<UserViewModel> MapToUserViewModel(ApplicationUser appUser)
        {
            var roles = await _userManager.GetRolesAsync(appUser); // جلب الأدوار
            return new UserViewModel
            {
                Id = appUser.Id,
                UserName = appUser.UserName ?? string.Empty,
                Email = appUser.Email ?? string.Empty,
                EmailConfirmed = appUser.EmailConfirmed,
                FirstName = appUser.FirstName,
                LastName = appUser.LastName,
                DateOfBirth = appUser.DateOfBirth,
                Address = appUser.Address,
                City = appUser.City,
                State = appUser.State,
                PostalCode = appUser.PostalCode,
                Country = appUser.Country,
                PhoneNumber = appUser.PhoneNumber, // IdentityUser لديه خاصية PhoneNumber
                ProfilePictureUrl = appUser.ProfilePictureUrl,
                Bio = appUser.Bio,
                CreatedAt = appUser.CreatedAt,
                UpdatedAt = appUser.UpdatedAt,
                IsActive = appUser.IsActive,
                Roles = roles.ToList() // تعيين الأدوار
            };
        }

        public async Task<IEnumerable<UserViewModel>> GetAllUsersAsync(string? searchTerm = null)
        {
            try
            {
                var usersQuery = _userManager.Users.AsQueryable();

                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    usersQuery = usersQuery.Where(u =>
                        u.UserName!.Contains(searchTerm) ||
                        u.Email!.Contains(searchTerm) ||
                        (u.FirstName != null && u.FirstName.Contains(searchTerm)) ||
                        (u.LastName != null && u.LastName.Contains(searchTerm)) ||
                        (u.Address != null && u.Address.Contains(searchTerm)) ||
                        (u.City != null && u.City.Contains(searchTerm)) ||
                        (u.Country != null && u.Country.Contains(searchTerm))
                    );
                }

                var users = await usersQuery.ToListAsync();
                var userViewModels = new List<UserViewModel>();
                foreach (var user in users)
                {
                    userViewModels.Add(await MapToUserViewModel(user));
                }
                return userViewModels;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all users.");
                return Enumerable.Empty<UserViewModel>();
            }
        }


        public async Task<UserViewModel?> GetUserByIdAsync(string id)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(id);
                return user != null ? await MapToUserViewModel(user) : null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user by ID: {UserId}", id);
                return null;
            }
        }

        public async Task<UserViewModel?> GetUserByEmailAsync(string email)
        {
            try
            {
                var user = await _userManager.FindByEmailAsync(email);
                return user != null ? await MapToUserViewModel(user) : null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user by email: {UserEmail}", email);
                return null;
            }
        }


        public async Task<bool> AddUserAsync(UserCreateModel model, string password)
        {
            try
            {
                var appUser = new ApplicationUser
                {
                    Id = model.Id, // استخدم الـ Id من النموذج
                    UserName = model.UserName,
                    Email = model.Email,
                    EmailConfirmed = model.EmailConfirmed,
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    DateOfBirth = model.DateOfBirth,
                    Address = model.Address,
                    City = model.City,
                    State = model.State,
                    PostalCode = model.PostalCode,
                    Country = model.Country,
                    PhoneNumber = model.PhoneNumber,
                    ProfilePictureUrl = model.ProfilePictureUrl,
                    Bio = model.Bio,
                    CreatedAt = DateTime.UtcNow, // يتم تعيينها هنا
                    UpdatedAt = DateTime.UtcNow, // يتم تعيينها هنا
                    IsActive = model.IsActive
                };

                var result = await _userManager.CreateAsync(appUser, password);
                if (!result.Succeeded)
                {
                    foreach (var error in result.Errors)
                    {
                        _logger.LogError("Error creating user {UserName}: {ErrorDescription}", model.UserName, error.Description);
                    }
                }
                return result.Succeeded;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding user: {UserName}", model.UserName);
                return false;
            }
        }

        public async Task<bool> UpdateUserAsync(UserUpdateModel model)
        {
            try
            {
                var appUser = await _userManager.FindByIdAsync(model.Id);
                if (appUser == null)
                {
                    _logger.LogWarning("Attempted to update a user that does not exist: {UserId}", model.Id);
                    return false;
                }

                appUser.UserName = model.UserName;
                appUser.Email = model.Email;
                appUser.EmailConfirmed = model.EmailConfirmed;
                appUser.FirstName = model.FirstName;
                appUser.LastName = model.LastName;
                appUser.DateOfBirth = model.DateOfBirth; // لا داعي لـ ?? DateTime.MinValue إذا كان DateOfBirth في النموذج DateTime?
                appUser.Address = model.Address;
                appUser.City = model.City;
                appUser.State = model.State;
                appUser.PostalCode = model.PostalCode;
                appUser.Country = model.Country;
                appUser.PhoneNumber = model.PhoneNumber;
                appUser.ProfilePictureUrl = model.ProfilePictureUrl;
                appUser.Bio = model.Bio;
                appUser.UpdatedAt = DateTime.UtcNow; // تحديث وقت التعديل
                appUser.IsActive = model.IsActive;

                var result = await _userManager.UpdateAsync(appUser);
                if (!result.Succeeded)
                {
                    foreach (var error in result.Errors)
                    {
                        _logger.LogError("Error updating user {UserName}: {ErrorDescription}", appUser.UserName, error.Description);
                    }
                }
                return result.Succeeded;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user: {UserId}", model.Id);
                return false;
            }
        }


        public async Task<bool> DeleteUserAsync(string id)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(id);
                if (user == null)
                {
                    _logger.LogWarning("Attempted to delete a user that does not exist: {UserId}", id);
                    return false;
                }

                var result = await _userManager.DeleteAsync(user);
                if (!result.Succeeded)
                {
                    foreach (var error in result.Errors)
                    {
                        _logger.LogError("Error deleting user {UserName}: {ErrorDescription}", user.UserName, error.Description);
                    }
                }
                return result.Succeeded;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting user: {UserId}", id);
                return false;
            }
        }


        public async Task<IEnumerable<UserViewModel>> SearchUsersAsync(string searchTerm)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(searchTerm))
                {
                    return await GetAllUsersAsync();
                }

                var users = await _userManager.Users
                    .Where(u => u.UserName!.Contains(searchTerm) ||
                                u.Email!.Contains(searchTerm) ||
                                (u.FirstName != null && u.FirstName.Contains(searchTerm)) ||
                                (u.LastName != null && u.LastName.Contains(searchTerm)) ||
                                (u.Address != null && u.Address.Contains(searchTerm)) ||
                                (u.City != null && u.City.Contains(searchTerm)) ||
                                (u.Country != null && u.Country.Contains(searchTerm)))
                    .ToListAsync();

                var userViewModels = new List<UserViewModel>();
                foreach (var user in users)
                {
                    userViewModels.Add(await MapToUserViewModel(user));
                }
                return userViewModels;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching users with term: {SearchTerm}", searchTerm);
                return Enumerable.Empty<UserViewModel>();
            }
        }
    }
}
