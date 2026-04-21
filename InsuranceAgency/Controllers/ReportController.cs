using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InsuranceAgency.Data;
using InsuranceAgency.Models;

namespace InsuranceAgency.Controllers
{
    public class ReportController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult PeriodReport()
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Admin" && role != "Agent")
            {
                return RedirectToAction("AccessDenied", "Account");
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> PeriodReport(DateTime startDate, DateTime endDate)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Admin" && role != "Agent")
            {
                return RedirectToAction("AccessDenied", "Account");
            }

            var contracts = await _context.InsuranceContracts
                .Include(c => c.Client)
                .Include(c => c.Service)
                .Where(c => c.StartDate >= startDate && c.StartDate <= endDate)
                .ToListAsync();

            ViewBag.StartDate = startDate;
            ViewBag.EndDate = endDate;
            ViewBag.TotalSum = contracts.Sum(c => c.InsuranceSum);
            ViewBag.TotalPremium = contracts.Sum(c => c.Premium);
            ViewBag.Count = contracts.Count;

            return View("ReportResult", contracts);
        }

        public async Task<IActionResult> ProblemContracts()
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Admin" && role != "Agent")
            {
                return RedirectToAction("AccessDenied", "Account");
            }

            var problemContracts = await _context.InsuranceContracts
                .Include(c => c.Client)
                .Include(c => c.Service)
                .Where(c => c.EndDate < DateTime.Now.AddDays(7) && c.Status == "Активен")
                .ToListAsync();

            ViewBag.Message = "Договоры с истекающим сроком (менее 7 дней)";
            return View(problemContracts);
        }
    }
}