namespace HospitalSingletonApp.Models
{
    public class Appointment
    {
        public int Id { get; set; }
        public DateTime StartTime { get; set; }
        public string Reason { get; set; } = string.Empty;
        public string Status { get; set; } = "Scheduled";

        public int PatientId { get; set; }
        public Patient? Patient { get; set; }

        public int ClinicianId { get; set; }
        public Clinician? Clinician { get; set; }
    }
}
