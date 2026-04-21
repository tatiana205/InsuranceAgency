using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InsuranceAgency.Data;
using InsuranceAgency.Models;

namespace InsuranceAgency.Controllers
{
    public class ContractController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ContractController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Admin" && role != "Agent")
            {
                return RedirectToAction("AccessDenied", "Account");
            }

            var contracts = await _context.InsuranceContracts
                .Include(c => c.Client)
                .Include(c => c.Service)
                .ToListAsync();
            return View(contracts);
        }

        public IActionResult Create()
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Admin" && role != "Agent")
            {
                return RedirectToAction("AccessDenied", "Account");
            }

            ViewBag.Clients = _context.Clients.ToList();
            ViewBag.Services = _context.InsuranceServices.Where(s => s.IsActive).ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(InsuranceContract contract)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Admin" && role != "Agent")
            {
                return RedirectToAction("AccessDenied", "Account");
            }

            contract.ContractNumber = "ДОГ-" + DateTime.Now.ToString("yyyyMMddHHmmss");
            contract.CreatedAt = DateTime.Now;
            contract.Status = "Активен";

            var service = await _context.InsuranceServices.FindAsync(contract.ServiceId);
            if (service != null)
            {
                contract.Premium = contract.InsuranceSum * (service.BaseRate / 100);
            }

            _context.InsuranceContracts.Add(contract);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Admin")
            {
                return RedirectToAction("AccessDenied", "Account");
            }

            var contract = await _context.InsuranceContracts.FindAsync(id);
            if (contract == null)
            {
                return NotFound();
            }

            ViewBag.Clients = _context.Clients.ToList();
            ViewBag.Services = _context.InsuranceServices.Where(s => s.IsActive).ToList();
            return View(contract);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, InsuranceContract contract)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Admin")
            {
                return RedirectToAction("AccessDenied", "Account");
            }

            if (id != contract.Id)
            {
                return NotFound();
            }

            var service = await _context.InsuranceServices.FindAsync(contract.ServiceId);
            if (service != null)
            {
                contract.Premium = contract.InsuranceSum * (service.BaseRate / 100);
            }

            _context.Update(contract);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Admin")
            {
                return RedirectToAction("AccessDenied", "Account");
            }

            var contract = await _context.InsuranceContracts
                .Include(c => c.Client)
                .Include(c => c.Service)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (contract == null)
            {
                return NotFound();
            }

            return View(contract);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Admin")
            {
                return RedirectToAction("AccessDenied", "Account");
            }

            var contract = await _context.InsuranceContracts.FindAsync(id);
            if (contract != null)
            {
                _context.InsuranceContracts.Remove(contract);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}