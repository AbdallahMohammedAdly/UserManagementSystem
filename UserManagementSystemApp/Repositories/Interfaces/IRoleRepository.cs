using UserManagementSystemApp.ViewModel;
using UserManagementSystemApp.ViewModel.DTOs;

namespace UserManagementSystemApp.Repositories.Interfaces
{
    public interface IRoleRepository
    {
        
        Task<IEnumerable<RoleViewModel>> GetAllRolesAsync();

        Task<RoleViewModel?> GetRoleByIdAsync(string id);

       
        Task<RoleViewModel?> GetRoleByNameAsync(string roleName);

      
        Task<bool> AddRoleAsync(RoleCreateModel model);

       
        Task<bool> UpdateRoleAsync(RoleUpdateModel model);

     
        Task<bool> DeleteRoleAsync(string id);

      
        Task<UserRolesManagementViewModel?> GetUserRolesForManagementAsync(string userId);

        Task<bool> UpdateUserRolesAsync(string userId, List<string> selectedRoles);

        Task<UsersInRoleViewModel?> GetUsersInRoleAsync(string roleId);

    }
}
