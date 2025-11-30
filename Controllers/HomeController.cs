using HospitalSingletonApp.Data;
using HospitalSingletonApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalSingletonApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var config = HospitalConfigService.Instance;

            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);

            var todaysAppointments = await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Clinician)
                .Where(a => a.StartTime >= today && a.StartTime < tomorrow)
                .ToListAsync();

            var totalPatients = await _context.Patients.CountAsync();
            var totalClinicians = await _context.Clinicians.CountAsync();

            // Last 7 days vitals count for chart
            var last7Days = Enumerable.Range(0, 7)
                .Select(i => today.AddDays(-i))
                .OrderBy(d => d)
                .ToList();

            var vitalsPerDay = new List<int>();
            foreach (var day in last7Days)
            {
                var next = day.AddDays(1);
                int count = await _context.VitalReadings
                    .CountAsync(v => v.MeasuredAt >= day && v.MeasuredAt < next);
                vitalsPerDay.Add(count);
            }

            ViewBag.HospitalName = config.HospitalName;
            ViewBag.Theme = config.Theme;
            ViewBag.TotalPatients = totalPatients;
            ViewBag.TotalClinicians = totalClinicians;
            ViewBag.TodaysAppointments = todaysAppointments;
            ViewBag.Last7DaysLabels = last7Days.Select(d => d.ToString("dd MMM")).ToArray();
            ViewBag.VitalsPerDay = vitalsPerDay.ToArray();

            return View();
        }
    }
}
