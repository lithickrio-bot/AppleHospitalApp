using HospitalSingletonApp.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalSingletonApp.Controllers
{
    public class CliniciansController : Controller
    {
        private readonly AppDbContext _context;

        public CliniciansController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var clinicians = await _context.Clinicians
                .OrderBy(c => c.FullName)
                .ToListAsync();

            return View(clinicians);
        }
    }
}
