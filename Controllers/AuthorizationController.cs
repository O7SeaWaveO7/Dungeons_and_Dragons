using Microsoft.AspNetCore.Mvc;

namespace D_DWeb.Controllers
{
    public class AuthorizationController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
