using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using UserManagementSystemApp.Models;
using UserManagementSystemApp.Repositories.Interfaces;
using UserManagementSystemApp.ViewModel;
using UserManagementSystemApp.ViewModel.DTOs;

namespace UserManagementSystemApp.Repositories.repositories
{
    public class RoleRepository : IRoleRepository
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<RoleRepository> _logger; 

        public RoleRepository(RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager, ILogger<RoleRepository> logger)
        {
            _roleManager = roleManager;
            _userManager = userManager;
            _logger = logger;
        }

        private async Task<RoleViewModel> MapToRoleViewModel(IdentityRole role)
        {
            var usersInRole = await _userManager.GetUsersInRoleAsync(role.Name ?? string.Empty);
            return new RoleViewModel
            {
                Id = role.Id,
                Name = role.Name ?? string.Empty,
                UsersCount = usersInRole.Count
            };
        }

        public async Task<IEnumerable<RoleViewModel>> GetAllRolesAsync()
        {
            try
            {
                var roles = await _roleManager.Roles.ToListAsync();
                var roleViewModels = new List<RoleViewModel>();
                foreach (var role in roles)
                {
                    roleViewModels.Add(await MapToRoleViewModel(role));
                }
                return roleViewModels;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all roles.");
                return Enumerable.Empty<RoleViewModel>();
            }
        }

        public async Task<RoleViewModel?> GetRoleByIdAsync(string id)
        {
            try
            {
                var role = await _roleManager.FindByIdAsync(id);
                return role != null ? await MapToRoleViewModel(role) : null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting role by ID: {RoleId}", id);
                return null;
            }
        }

        public async Task<RoleViewModel?> GetRoleByNameAsync(string roleName)
        {
            try
            {
                var role = await _roleManager.FindByNameAsync(roleName);
                return role != null ? await MapToRoleViewModel(role) : null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting role by name: {RoleName}", roleName);
                return null;
            }
        }

        public async Task<bool> AddRoleAsync(RoleCreateModel model)
        {
            try
            {
                if (await _roleManager.RoleExistsAsync(model.Name))
                {
                    _logger.LogWarning("Attempted to add a role that already exists: {RoleName}", model.Name);
                    return false;
                }

                var role = new IdentityRole(model.Name);
                var result = await _roleManager.CreateAsync(role);
                if (!result.Succeeded)
                {
                    foreach (var error in result.Errors)
                    {
                        _logger.LogError("Error creating role {RoleName}: {ErrorDescription}", model.Name, error.Description);
                    }
                }
                return result.Succeeded;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding role: {RoleName}", model.Name);
                return false;
            }
        }

        public async Task<bool> UpdateRoleAsync(RoleUpdateModel model)
        {
            try
            {
                var role = await _roleManager.FindByIdAsync(model.Id);
                if (role == null)
                {
                    _logger.LogWarning("Attempted to update a role that does not exist: {RoleId}", model.Id);
                    return false;
                }

                var existingRoleWithSameName = await _roleManager.FindByNameAsync(model.Name);
                if (existingRoleWithSameName != null && existingRoleWithSameName.Id != role.Id)
                {
                    _logger.LogWarning("Attempted to update role {RoleId} to a name that already exists: {RoleName}", model.Id, model.Name);
                    return false;
                }

                role.Name = model.Name;
                role.NormalizedName = _roleManager.NormalizeKey(model.Name); 

                var result = await _roleManager.UpdateAsync(role);
                if (!result.Succeeded)
                {
                    foreach (var error in result.Errors)
                    {
                        _logger.LogError("Error updating role {RoleName}: {ErrorDescription}", model.Name, error.Description);
                    }
                }
                return result.Succeeded;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating role: {RoleId}", model.Id);
                return false;
            }
        }

        public async Task<bool> DeleteRoleAsync(string id)
        {
            try
            {
                var role = await _roleManager.FindByIdAsync(id);
                if (role == null)
                {
                    _logger.LogWarning("Attempted to delete a role that does not exist: {RoleId}", id);
                    return false;
                }

                
                var usersInRole = await _userManager.GetUsersInRoleAsync(role.Name ?? string.Empty);
                if (usersInRole.Any())
                {
                    _logger.LogWarning("Attempted to delete role {RoleName} with existing users.", role.Name);
                    return false; 
                }

                var result = await _roleManager.DeleteAsync(role);
                if (!result.Succeeded)
                {
                    foreach (var error in result.Errors)
                    {
                        _logger.LogError("Error deleting role {RoleName}: {ErrorDescription}", role.Name, error.Description);
                    }
                }
                return result.Succeeded;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting role: {RoleId}", id);
                return false;
            }
        }

        public async Task<UserRolesManagementViewModel?> GetUserRolesForManagementAsync(string userId)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                {
                    return null;
                }

                var allRoles = await _roleManager.Roles.ToListAsync();
                var userRoles = await _userManager.GetRolesAsync(user);

                var userRoleViewModels = allRoles.Select(role => new UserRoleViewModel
                {
                    RoleId = role.Id,
                    RoleName = role.Name ?? string.Empty,
                    IsSelected = userRoles.Contains(role.Name ?? string.Empty)
                }).ToList();

                return new UserRolesManagementViewModel
                {
                    UserId = user.Id,
                    UserName = user.UserName ?? string.Empty,
                    UserEmail = user.Email ?? string.Empty,
                    Roles = userRoleViewModels
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user roles for management for user ID: {UserId}", userId);
                return null;
            }
        }

        public async Task<bool> UpdateUserRolesAsync(string userId, List<string> selectedRoles)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                {
                    _logger.LogWarning("Attempted to update roles for a user that does not exist: {UserId}", userId);
                    return false;
                }

                var userRoles = await _userManager.GetRolesAsync(user);

                var rolesToAdd = selectedRoles.Except(userRoles).ToList();
                var addResult = await _userManager.AddToRolesAsync(user, rolesToAdd);
                if (!addResult.Succeeded)
                {
                    foreach (var error in addResult.Errors)
                    {
                        _logger.LogError("Error adding roles to user {UserId}: {ErrorDescription}", userId, error.Description);
                    }
                    return false;
                }

                var rolesToRemove = userRoles.Except(selectedRoles).ToList();
                var removeResult = await _userManager.RemoveFromRolesAsync(user, rolesToRemove);
                if (!removeResult.Succeeded)
                {
                    foreach (var error in removeResult.Errors)
                    {
                        _logger.LogError("Error removing roles from user {UserId}: {ErrorDescription}", userId, error.Description);
                    }
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user roles for user ID: {UserId}", userId);
                return false;
            }
        }

        public async Task<UsersInRoleViewModel?> GetUsersInRoleAsync(string roleId)
        {
            try
            {
                var role = await _roleManager.FindByIdAsync(roleId);
                if (role == null)
                {
                    return null;
                }

                var users = await _userManager.GetUsersInRoleAsync(role.Name ?? string.Empty);
                var userViewModels = users.Select(u => new UserViewModel
                {
                    Id = u.Id,
                    UserName = u.UserName ?? string.Empty,
                    Email = u.Email ?? string.Empty,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    PhoneNumber = u.PhoneNumber,
                    IsActive = u.IsActive // تأكد من أن ApplicationUser لديه خاصية IsActive
                }).ToList();

                return new UsersInRoleViewModel
                {
                    RoleId = role.Id,
                    RoleName = role.Name ?? string.Empty,
                    Users = userViewModels
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting users for role ID: {RoleId}", roleId);
                return null;
            }
        }
    }
}
