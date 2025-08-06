using System.ComponentModel.DataAnnotations;
using UserManagementSystemApp.Repositories.Interfaces;

namespace UserManagementSystemApp.ViewModel.DTOs
{
    public class UserCreateModel : IUser
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool EmailConfirmed { get; set; } = false;
        public string Password { get; set; } = string.Empty; // فقط لعملية الإنشاء
        [Compare("Password", ErrorMessage = "كلمة المرور وتأكيد كلمة المرور غير متطابقين.")]
        [DataType(DataType.Password)]
        [Display(Name = "تأكيد كلمة المرور")]
        public string ConfirmPassword { get; set; } = string.Empty; // لإضافة حقل تأكيد كلمة المرور

        // الخصائص الإضافية
        [Display(Name = "الاسم الأول")]
        public string? FirstName { get; set; }
        [Display(Name = "الاسم الأخير")]
        public string? LastName { get; set; }
        [Display(Name = "تاريخ الميلاد")]
        [DataType(DataType.Date)]
        public DateTime? DateOfBirth { get; set; }
        [Display(Name = "العنوان")]
        public string? Address { get; set; }
        [Display(Name = "المدينة")]
        public string? City { get; set; }
        [Display(Name = "الولاية/المحافظة")]
        public string? State { get; set; }
        [Display(Name = "الرمز البريدي")]
        public string? PostalCode { get; set; }
        [Display(Name = "البلد")]
        public string? Country { get; set; }
        [Display(Name = "رقم الهاتف")]
        public string? PhoneNumber { get; set; } // IdentityUser لديه PhoneNumber بالفعل، لكن نكرره للتجريد
        [Display(Name = "رابط صورة الملف الشخصي")]
        public string? ProfilePictureUrl { get; set; }
        [Display(Name = "السيرة الذاتية")]
        public string? Bio { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow; // يتم تعيينها تلقائياً
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow; // يتم تعيينها تلقائياً
        [Display(Name = "نشط")]
        public bool IsActive { get; set; } = true;
    }
}
