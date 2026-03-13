using Microsoft.AspNetCore.Mvc;

namespace WildWays.Controllers
{
    public class PrivacyController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Titel"] = "Privacy";
            return View();
        }
    }
}