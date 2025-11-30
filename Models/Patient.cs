namespace HospitalSingletonApp.Models
{
    public class Patient
    {
        public int Id { get; set; }
        public string NHSNumber { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;

        public ICollection<Appointment>? Appointments { get; set; }
        public ICollection<VitalReading>? VitalReadings { get; set; }
    }
}
