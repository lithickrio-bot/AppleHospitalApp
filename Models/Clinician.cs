namespace HospitalSingletonApp.Models
{
    public class Clinician
    {
        public int Id { get; set; }
        public string StaffId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty; // Doctor, Nurse, etc.
        public string Department { get; set; } = string.Empty;

        public ICollection<Appointment>? Appointments { get; set; }
    }
}
