using Microsoft.AspNetCore.Mvc;

namespace prjSession.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            string username = HttpContext.Session.GetString("Username");
            if (!string.IsNullOrEmpty(username))
            {
                return RedirectToAction("Login", "Account");
            }
            ViewBag.Username = username;    
            return View();
        }
    }
}
