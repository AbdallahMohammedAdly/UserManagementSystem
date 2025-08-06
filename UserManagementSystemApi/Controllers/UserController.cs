using Microsoft.AspNetCore.Mvc;

namespace UserManagementSystemApi.Controllers
{
    public class UserController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
