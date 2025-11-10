using Microsoft.AspNetCore.Mvc;

namespace prjSession.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Login ()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            if(!string.IsNullOrEmpty(username) && password == "password123")
            {
                HttpContext.Session.SetString("Username", username);
                return RedirectToAction("Index", "Dashboard");
            }
            ViewBag.Error = "Invalid username or password";
            return View();
        }
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}
