using System.ComponentModel.DataAnnotations;

namespace UserManagementSystemApp.ViewModel.DTOs
{
    public class RoleUpdateModel
    {
        public string Id { get; set; } = string.Empty;

        [Required(ErrorMessage = "اسم الدور مطلوب.")]
        [StringLength(256, ErrorMessage = "اسم الدور لا يمكن أن يتجاوز 256 حرفًا.")]
        [Display(Name = "اسم الدور")]
        public string Name { get; set; } = string.Empty;
    }
}
