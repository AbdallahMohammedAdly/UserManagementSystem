using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserManagementSystemApp.Repositories.Interfaces;
using UserManagementSystemApp.ViewModel.DTOs;
using UserManagementSystemApp.ViewModel; // تأكد من وجود هذا using

namespace UserManagementSystemApp.Controllers
{

    //[Authorize(Roles = "Admin")]
    public class RoleController : Controller
    {
        private readonly IRoleRepository _roleRepository;
        private readonly IUserRepository _userRepository;
        private readonly ILogger<RoleController> _logger;

        public RoleController(IRoleRepository roleRepository, IUserRepository userRepository, ILogger<RoleController> logger)
        {
            _roleRepository = roleRepository;
            _userRepository = userRepository;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var roles = await _roleRepository.GetAllRolesAsync();
                return View(roles);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all roles.");
                TempData["ErrorMessage"] = "حدث خطأ أثناء تحميل الأدوار.";
                return View(Enumerable.Empty<RoleViewModel>());
            }
        }

        // GET: Role/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Role/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RoleCreateModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var result = await _roleRepository.AddRoleAsync(model);
                    if (result)
                    {
                        TempData["SuccessMessage"] = "تم إضافة الدور بنجاح.";
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "فشل في إضافة الدور. قد يكون الدور موجودًا بالفعل.");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error creating role: {RoleName}", model.Name);
                    ModelState.AddModelError(string.Empty, "حدث خطأ أثناء إضافة الدور.");
                }
            }
            return View(model);
        }

        // GET: Role/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var role = await _roleRepository.GetRoleByIdAsync(id);
            if (role == null)
            {
                return NotFound();
            }

            var model = new RoleUpdateModel { Id = role.Id, Name = role.Name };
            return View(model);
        }

        // POST: Role/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, RoleUpdateModel model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var result = await _roleRepository.UpdateRoleAsync(model);
                    if (result)
                    {
                        TempData["SuccessMessage"] = "تم تحديث الدور بنجاح.";
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "فشل في تحديث الدور. قد يكون الاسم مستخدمًا لدور آخر أو الدور غير موجود.");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error updating role: {RoleId}", id);
                    ModelState.AddModelError(string.Empty, "حدث خطأ أثناء تحديث الدور.");
                }
            }
            return View(model);
        }

        // GET: Role/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var role = await _roleRepository.GetRoleByIdAsync(id);
            if (role == null)
            {
                return NotFound();
            }

            return View(role);
        }

        // POST: Role/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            try
            {
                var result = await _roleRepository.DeleteRoleAsync(id);
                if (result)
                {
                    TempData["SuccessMessage"] = "تم حذف الدور بنجاح.";
                }
                else
                {
                    TempData["ErrorMessage"] = "فشل في حذف الدور. قد يكون الدور يحتوي على مستخدمين أو غير موجود.";
                }
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting role with ID: {RoleId}", id);
                TempData["ErrorMessage"] = "حدث خطأ أثناء حذف الدور.";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: Role/ManageUserRoles/userId
        [HttpGet]
        public async Task<IActionResult> ManageUserRoles(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var model = await _roleRepository.GetUserRolesForManagementAsync(id);
            if (model == null)
            {
                return NotFound("المستخدم غير موجود.");
            }

            return View(model);
        }

        // POST: Role/ManageUserRoles
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ManageUserRoles(UserRolesManagementViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "حدث خطأ في البيانات المدخلة.";
                return View(model);
            }

            try
            {
                var selectedRoles = model.Roles.Where(r => r.IsSelected).Select(r => r.RoleName).ToList();

                var result = await _roleRepository.UpdateUserRolesAsync(model.UserId, selectedRoles);
                if (result)
                {
                    TempData["SuccessMessage"] = $"تم تحديث أدوار المستخدم {model.UserName} بنجاح.";
                    return RedirectToAction("Index", "User");
                }
                else
                {
                    TempData["ErrorMessage"] = $"فشل في تحديث أدوار المستخدم {model.UserName}.";
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating roles for user {UserId}", model.UserId);
                TempData["ErrorMessage"] = "حدث خطأ أثناء تحديث أدوار المستخدم.";
                return View(model);
            }
        }
        // الكود الأصلي الذي كان صحيحاً
        [HttpGet("Role/DetailsUsersInRole/{id}")]
        public async Task<IActionResult> DetailsUsersInRole(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var model = await _roleRepository.GetUsersInRoleAsync(id);
            if (model == null)
            {
                return NotFound("الدور غير موجود.");
            }

            return View(model);
        }
    }
}