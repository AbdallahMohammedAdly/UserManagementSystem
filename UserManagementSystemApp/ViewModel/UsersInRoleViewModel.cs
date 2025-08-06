using UserManagementSystemApp.ViewModel.DTOs;

namespace UserManagementSystemApp.ViewModel
{
    public class UsersInRoleViewModel
    {
        public string RoleId { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty;
        public List<UserViewModel> Users { get; set; } = new List<UserViewModel>();
    }
}
