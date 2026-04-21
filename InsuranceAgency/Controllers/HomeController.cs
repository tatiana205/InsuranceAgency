using Microsoft.AspNetCore.Mvc;

namespace InsuranceAgency.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}