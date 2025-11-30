using HospitalSingletonApp.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalSingletonApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Patient> Patients => Set<Patient>();
        public DbSet<Clinician> Clinicians => Set<Clinician>();
        public DbSet<Appointment> Appointments => Set<Appointment>();
        public DbSet<VitalReading> VitalReadings => Set<VitalReading>();
    }
}
