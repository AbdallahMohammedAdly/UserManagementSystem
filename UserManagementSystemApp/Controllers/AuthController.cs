using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using UserManagementSystemApp.Models;
using UserManagementSystemApp.Models.Auth;
using UserManagementSystemApp.Repositories.Interfaces;
using UserManagementSystemApp.ViewModel.DTOs;

namespace UserManagementSystemApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : Controller
    {
        
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IJwtService _jwtService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IJwtService jwtService,
            ILogger<AuthController> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _jwtService = jwtService;
            _logger = logger;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                _logger.LogWarning("Login failed for email: {Email} - User not found.", model.Email);
                return Unauthorized(new { message = "بيانات الاعتماد غير صحيحة." });
            }

            var result = await _signInManager.CheckPasswordSignInAsync(user, model.Password, lockoutOnFailure: false);

            if (result.Succeeded)
            {
                // إذا كنت تستخدم IUser في JwtService، تأكد من تحويل ApplicationUser إلى IUser
                // أو قم بتعديل GenerateJwtToken لقبول ApplicationUser مباشرة
                var userAsIUser = new UserViewModel // تحويل لـ IUser
                {
                    Id = user.Id,
                    UserName = user.UserName ?? string.Empty,
                    Email = user.Email ?? string.Empty,
                    EmailConfirmed = user.EmailConfirmed,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    PhoneNumber = user.PhoneNumber
                    // لا تمرر معلومات حساسة مثل كلمات المرور أو الـ Hashes
                };

                var accessToken = _jwtService.GenerateJwtToken(userAsIUser);
                var refreshToken = _jwtService.GenerateRefreshToken();

                // في تطبيق حقيقي، يجب تخزين Refresh Token في قاعدة البيانات للمستخدم
                // وربطه بـ Access Token.
                // مثال (يحتاج إلى عمود في ApplicationUser أو جدول منفصل):
                // user.RefreshToken = refreshToken;
                // user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(Convert.ToDouble(_configuration["Jwt:RefreshTokenExpirationDays"]));
                // await _userManager.UpdateAsync(user);

                _logger.LogInformation("User {UserName} logged in successfully.", user.UserName);

                return Ok(new AuthResponse
                {
                    AccessToken = accessToken,
                    RefreshToken = refreshToken,
                    UserId = user.Id,
                    UserName = user.UserName ?? string.Empty,
                    Email = user.Email ?? string.Empty
                });
            }
            else if (result.IsLockedOut)
            {
                _logger.LogWarning("Login failed for email: {Email} - User locked out.", model.Email);
                return Unauthorized(new { message = "تم قفل حسابك بسبب محاولات تسجيل دخول فاشلة متعددة. يرجى المحاولة لاحقًا." });
            }
            else if (result.IsNotAllowed)
            {
                _logger.LogWarning("Login failed for email: {Email} - User not allowed to sign in.", model.Email);
                return Unauthorized(new { message = "غير مسموح لك بتسجيل الدخول. قد تحتاج إلى تأكيد بريدك الإلكتروني." });
            }
            else
            {
                _logger.LogWarning("Login failed for email: {Email} - Invalid credentials.", model.Email);
                return Unauthorized(new { message = "بيانات الاعتماد غير صحيحة." });
            }
        }

        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // في تطبيق حقيقي، يجب التحقق من Refresh Token من قاعدة البيانات
            // للتأكد من أنه صالح وغير مستخدم.
            if (!_jwtService.ValidateRefreshToken(model.RefreshToken))
            {
                _logger.LogWarning("Invalid refresh token provided.");
                return BadRequest(new { message = "Refresh Token غير صالح." });
            }

            // ابحث عن المستخدم المرتبط بـ Refresh Token (إذا كنت تخزنه في قاعدة البيانات)
            // For simplicity, let's assume we can regenerate for any valid user for now.
            // في الواقع، يجب أن يكون هناك ربط بين Refresh Token والمستخدم.
            // مثال: var user = await _userManager.Users.SingleOrDefaultAsync(u => u.RefreshToken == model.RefreshToken);
            // إذا لم يكن لديك ربط مباشر، ستحتاج إلى استخراج معرف المستخدم من الـ Access Token المنتهي صلاحيته
            // أو من الـ Refresh Token نفسه إذا كان JWT.
            // هنا، سنبسط الأمر ونفترض أننا سنقوم بتجديد الرمز لمستخدم موجود.
            // هذا الجزء يحتاج إلى تعديل كبير في تطبيق حقيقي لإدارة Refresh Tokens بشكل صحيح.
            var user = await _userManager.FindByEmailAsync("example@example.com"); // استبدل هذا بمنطق استرجاع المستخدم الفعلي
            if (user == null)
            {
                _logger.LogWarning("User not found for refresh token.");
                return Unauthorized(new { message = "المستخدم غير موجود." });
            }

            var userAsIUser = new UserViewModel
            {
                Id = user.Id,
                UserName = user.UserName ?? string.Empty,
                Email = user.Email ?? string.Empty,
                EmailConfirmed = user.EmailConfirmed
            };

            var newAccessToken = _jwtService.GenerateJwtToken(userAsIUser);
            var newRefreshToken = _jwtService.GenerateRefreshToken();

            // تحديث Refresh Token في قاعدة البيانات للمستخدم
            // user.RefreshToken = newRefreshToken;
            // user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(Convert.ToDouble(_configuration["Jwt:RefreshTokenExpirationDays"]));
            // await _userManager.UpdateAsync(user);

            _logger.LogInformation("Tokens refreshed for user {UserName}.", user.UserName);

            return Ok(new AuthResponse
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken,
                UserId = user.Id,
                UserName = user.UserName ?? string.Empty,
                Email = user.Email ?? string.Empty
            });
        }
    }
}

