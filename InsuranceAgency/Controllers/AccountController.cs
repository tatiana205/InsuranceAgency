using Microsoft.AspNetCore.Mvc;

namespace InsuranceAgency.Controllers
{
    public class AccountController : Controller
    {
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string password, string returnUrl = null)
        {
            if (!string.IsNullOrEmpty(email))
            {
                HttpContext.Session.SetString("UserEmail", email);

                if (email == "admin@mail.com")
                    HttpContext.Session.SetString("UserRole", "Admin");
                else if (email == "agent@mail.com")
                    HttpContext.Session.SetString("UserRole", "Agent");
                else
                    HttpContext.Session.SetString("UserRole", "Client");

                return Redirect(returnUrl ?? "/");
            }
            ViewBag.Error = "Введите email";
            return View();
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(string email, string password, string fullName)
        {
            if (!string.IsNullOrEmpty(email))
            {
                HttpContext.Session.SetString("UserEmail", email);
                HttpContext.Session.SetString("UserFullName", fullName ?? "");
                HttpContext.Session.SetString("UserRole", "Client");
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}