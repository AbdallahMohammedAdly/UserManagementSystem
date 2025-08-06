using System.ComponentModel.DataAnnotations;
using UserManagementSystemApp.Repositories.Interfaces;

namespace UserManagementSystemApp.ViewModel.DTOs
{
    public class UserUpdateModel : IUser
    {
        public string Id { get; set; } = string.Empty;
        [Display(Name = "اسم المستخدم")]
        public string UserName { get; set; } = string.Empty;
        [Display(Name = "البريد الإلكتروني")]
        public string Email { get; set; } = string.Empty;
        [Display(Name = "البريد الإلكتروني مؤكد")]
        public bool EmailConfirmed { get; set; }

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
        public string? PhoneNumber { get; set; }
        [Display(Name = "رابط صورة الملف الشخصي")]
        public string? ProfilePictureUrl { get; set; }
        [Display(Name = "السيرة الذاتية")]
        public string? Bio { get; set; }
        public DateTime CreatedAt { get; set; } // يجب أن تكون موجودة للقراءة فقط
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow; // يتم تحديثها عند التعديل
        [Display(Name = "نشط")]
        public bool IsActive { get; set; }
    }

}
