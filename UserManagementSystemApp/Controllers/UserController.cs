using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserManagementSystemApp.ViewModel.DTOs;
using UserManagementSystemApp.Repositories.Interfaces;
using UserManagementSystemApp.Models;

namespace UserManagementSystemApp.Controllers 
{
    public class UserController : Controller
    {
        private readonly IUserRepository _userRepository;
        private readonly ILogger<UserController> _logger;
        private readonly UserManager<ApplicationUser> _userManager; 

        public UserController(IUserRepository userRepository, ILogger<UserController> logger, UserManager<ApplicationUser> userManager)
        {
            _userRepository = userRepository;
            _userManager = userManager;
            _logger = logger;
        }

        // GET: User
        public async Task<IActionResult> Index(string searchTerm)
        {
            try
            {
                // GetAllUsersAsync و SearchUsersAsync يرجعان بالفعل IEnumerable<UserViewModel>
                // لذا لا حاجة للتحويل اليدوي هنا
                IEnumerable<UserViewModel> users;
                if (!string.IsNullOrEmpty(searchTerm))
                {
                    // تأكد أن SearchUsersAsync في IUserRepository ترجع UserViewModel
                    // (بناءً على immersive "user-repository-update" هي كذلك)
                    users = await _userRepository.SearchUsersAsync(searchTerm);
                }
                else
                {
                    users = await _userRepository.GetAllUsersAsync();
                }

                ViewBag.SearchTerm = searchTerm; // لتعبئة حقل البحث بعد البحث
                return View(users); // تمرير IEnumerable<UserViewModel> مباشرة
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all users.");
                TempData["ErrorMessage"] = "حدث خطأ أثناء تحميل المستخدمين.";
                return View("Error"); // صفحة خطأ عامة
            }
        }

        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // GetUserByIdAsync يرجع UserViewModel بالفعل، والذي يتضمن الأدوار
            var user = await _userRepository.GetUserByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }
            return View(user); // تمرير UserViewModel مباشرة إلى View Details
        }

        // GET: User/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: User/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UserCreateModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // التحقق مما إذا كان البريد الإلكتروني مستخدمًا بالفعل
                    if (await _userManager.FindByEmailAsync(model.Email) != null)
                    {
                        ModelState.AddModelError("Email", "البريد الإلكتروني هذا مستخدم بالفعل.");
                        return View(model);
                    }
                    // التحقق من اسم المستخدم (UserName) يجب أن يكون فريدًا أيضًا
                    if (await _userManager.FindByNameAsync(model.UserName) != null) // استخدام UserManager.FindByNameAsync
                    {
                        ModelState.AddModelError("UserName", "اسم المستخدم هذا مستخدم بالفعل.");
                        return View(model);
                    }

                    var result = await _userRepository.AddUserAsync(model, model.Password);
                    if (result)
                    {
                        TempData["SuccessMessage"] = "تم إضافة المستخدم بنجاح.";
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "فشل في إضافة المستخدم.");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error creating user.");
                    ModelState.AddModelError(string.Empty, "حدث خطأ أثناء إضافة المستخدم.");
                }
            }
            return View(model);
        }

        // GET: User/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // GetUserByIdAsync يرجع UserViewModel بالفعل
            var user = await _userRepository.GetUserByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            // تحويل UserViewModel إلى UserUpdateModel للعرض في النموذج
            // يمكنك استخدام AutoMapper هنا لتبسيط هذا التحويل
            var model = new UserUpdateModel
            {
                Id = user.Id,
                UserName = user.UserName,
                Email = user.Email,
                EmailConfirmed = user.EmailConfirmed,
                FirstName = user.FirstName,
                LastName = user.LastName,
                DateOfBirth = user.DateOfBirth,
                Address = user.Address,
                City = user.City,
                State = user.State,
                PostalCode = user.PostalCode,
                Country = user.Country,
                PhoneNumber = user.PhoneNumber,
                ProfilePictureUrl = user.ProfilePictureUrl,
                Bio = user.Bio,
                CreatedAt = user.CreatedAt, // مهم للاحتفاظ بقيمة الإنشاء
                IsActive = user.IsActive
            };
            return View(model);
        }

        // POST: User/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, UserUpdateModel model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var result = await _userRepository.UpdateUserAsync(model);
                    if (result)
                    {
                        TempData["SuccessMessage"] = "تم تحديث المستخدم بنجاح.";
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "فشل في تحديث المستخدم.");
                    }
                }
                catch (DbUpdateConcurrencyException) // للتعامل مع مشاكل التزامن
                {
                    if (await _userRepository.GetUserByIdAsync(model.Id) == null)
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error updating user with ID: {UserId}", id);
                    ModelState.AddModelError(string.Empty, "حدث خطأ أثناء تحديث المستخدم.");
                }
            }
            return View(model);
        }

        // GET: User/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // GetUserByIdAsync يرجع UserViewModel بالفعل
            var user = await _userRepository.GetUserByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }
            return View(user); // تمرير UserViewModel مباشرة إلى View Delete
        }

        // POST: User/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            try
            {
                var result = await _userRepository.DeleteUserAsync(id);
                if (result)
                {
                    TempData["SuccessMessage"] = "تم حذف المستخدم بنجاح.";
                }
                else
                {
                    TempData["ErrorMessage"] = "فشل في حذف المستخدم.";
                }
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting user with ID: {UserId}", id);
                TempData["ErrorMessage"] = "حدث خطأ أثناء حذف المستخدم.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpGet("User/ManageRoles/{id}")]
        //[Authorize(Roles = "Admin")] 
        public IActionResult ManageRoles(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }
            return RedirectToAction("ManageUserRoles", "Role", new { id = id });
        }
    }
}
